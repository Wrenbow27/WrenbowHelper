using System;
using System.Collections.Generic;
using System.Linq;
using Celeste;
using Celeste.Mod.Backdrops;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.WrenbowHelper.Effects;

[CustomBackdrop("WrenbowHelper/PaintDrips")]
public class PaintDrips : Backdrop
{
    private class Drop
    {
        internal PaintDrips paintDrips;
        internal float x;
        internal float y;
        internal float speed;
        internal Color color;

        //Used for initialising the drops above the screen at sorted y values to guarentee good draw order on first pass
        internal Drop(PaintDrips initPaintDrips, float inity, float initSpeed)
        {
            paintDrips = initPaintDrips;
            x = (int)Random.Shared.NextFloat(paintDrips.maxx - paintDrips.minx)+paintDrips.minx;
            y = inity;
            speed = initSpeed;
            color = paintDrips.GetColor();
        }

        //Used for continuous recreation at the top of the screen
        internal Drop(PaintDrips initPaintDrips, float initSpeed)
        {
            paintDrips = initPaintDrips;
            x = (int)Random.Shared.NextFloat(paintDrips.maxx - paintDrips.minx)+paintDrips.minx;
            y = paintDrips.miny;
            speed = initSpeed;
            color = paintDrips.GetColor();
        }

        internal bool Update()
        {
            y += speed * Engine.DeltaTime;
            return y > paintDrips.maxy;
        }
    }

    private class Trail
    {
        internal float x;
        internal float y;
        internal float speed;
        internal Color color;
        internal Trail(float initx, float inity, float initSpeed, Color initColor)
        {
            x = initx;
            y = inity;
            speed = initSpeed;
            color = initColor;
        }

        internal bool Update()
        {
            y += speed * Engine.DeltaTime;
            return y > 320;
        }
    }

    private readonly Color[] colors;
    private readonly List<Trail> trails = new();
    private readonly bool asGradient;
    private readonly bool flip;
    private readonly float speed;
    private readonly int nDrops;
    private readonly int minx;
    private readonly int maxx;
    private readonly int miny;
    private readonly int maxy;
    private readonly List<Drop> drops = new();
    private readonly float radius;

    public PaintDrips(BinaryPacker.Element data)
    {
        string[] colorsAsStrings = data.Attr("colors", "ff0000,00ff00,0000ff").Split(',');
        colors = new Color[colorsAsStrings.Length];
        for (int i = 0; i < colorsAsStrings.Length; i++)
        {
            colors[i] = Calc.HexToColor(colorsAsStrings[i]);
        }
        asGradient = data.AttrBool("asGradient", true) && colors.Length >= 2;
        flip = data.AttrBool("flip", false);
        speed = data.AttrFloat("speed", 30f);
        nDrops = 20;
        minx = 0;
        maxx = 320;
        miny = 0;
        maxy = 184;
        radius = 2;
        //If each drop randomly chooses its own y value you can end up with "later" drops underneath "earlier" ones
        //Fix by preallocating the random y values so that the first drops in the list are the lowest
        float[] yVals = new float[nDrops];
        for (int i = 0; i < nDrops; i++)
        {
            yVals[i] = -1*Random.Shared.NextFloat(maxy*Random.Shared.NextSingle()+miny);
        }
        yVals.Sort<float>();
        for (int i = 0; i < nDrops; i++)
        {
            drops.Add(new Drop(this, yVals[nDrops-i-1], speed));
        }
    }

    public override void Render(Scene scene)
    {
        //Draw oldest trails first (towards i = 0)
        for (int i = 0; i < trails.Count; i++)
        {
            Trail trail = trails[i];
            Draw.Line(trail.x, maxy, trail.x, trail.y, trail.color, radius);
        }
        //Draw oldest drops first (towards i = 0)
        for (int i = 0; i < drops.Count; i++)
        {
            Drop drop = drops[i];
            Draw.Rect(drop.x - radius, drop.y - radius, 2 * radius, 2 * radius, drop.color);
            Draw.Line(drop.x, drop.y, drop.x, miny, drop.color, radius);
        }
    }

    public override void Update(Scene scene)
    {
        base.Update(scene);
        //These loops are backwards to prevent index oob errors because entries are being removed
        for (int i = drops.Count - 1; i >= 0; i--)
        {
            Drop drop = drops[i];
            if (drop.Update())
            {
                trails.Add(new Trail(drop.x, miny, speed*0.8f, drop.color));
                drops.RemoveAt(i);
                drops.Add(new Drop(this, speed));
            }
        }
        for (int i = trails.Count - 1; i >= 0; i--)
        {
            if (trails[i].Update())
            {
                trails.RemoveAt(i);
            }
        }
    }

    private Color GetColor()
    {
        int irand;
        if (asGradient)
        {
            irand = Random.Shared.Next(colors.Length - 1);
            float xrand = Random.Shared.NextSingle();
            return Color.Lerp(colors[irand], colors[irand + 1], xrand);
        }
        else
        {
            irand = Random.Shared.Next(colors.Length);
            return this.colors[irand];
        }
    }
}

