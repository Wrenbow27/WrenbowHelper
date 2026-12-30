local paintDrips = {
    name = "WrenbowHelper/PaintDrips",

    fieldInformation = {
        colors = {
            fieldType = "list",
            minimumElements = 1,
            elementDefault = "ffffff",
            elementOptions = {
                fieldType = "color",
                allowXNAColors = false
            }
        },
        speed = {
            fieldType = "number",
            minimumValue = 0.0,
        }
    },

    defaultData = {
        colors = "ff0000,00ff00,0000ff",
        asGradient = true,
        flip = false,
        speed = 30.0,
    },
}

return paintDrips