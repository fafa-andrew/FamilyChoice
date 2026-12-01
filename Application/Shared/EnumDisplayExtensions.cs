using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Application.Shared;

public static class EnumDisplayExtensions
{
    public static string GetDisplayName(
        this Enum value, 
        bool removeUnderscores = false,
        bool toUpper = false,
        bool doPascalSpacing = false)
    {
        var type = value.GetType();
        var member = type.GetMember(value.ToString()).FirstOrDefault();
        if (member is null) return value.ToString();

        // Prefer [Display]
        var display = member.GetCustomAttribute<DisplayAttribute>();
        if (display is not null)
        {
            var name = display.GetName();
            if (!string.IsNullOrWhiteSpace(name))
            {
                name = removeUnderscores ? name.Replace("_", " ") : name;
                name = toUpper ? name.ToUpper() : name;
                return name;
            }
        }

        // Fallback to [Description]
        var description = member.GetCustomAttribute<DescriptionAttribute>();
        if (description is not null && !string.IsNullOrWhiteSpace(description.Description))
            return description.Description;

        // Fallback to enum identifier
        var final = FormatEnumName(value.ToString(), doPascalSpacing);
        return final;
    }
    
    private static string FormatEnumName(string value, bool doPascalSpacing = false)
    {
        // UPPER_SNAKE_CASE or snake_case
        if (value.Contains('_')) return value.Replace("_", " ");

        // PascalCase / camelCase
        return doPascalSpacing ? Regex.Replace(value, "(?<!^)([A-Z])", " $1") : value;
    }

}