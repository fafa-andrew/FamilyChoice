using Application.Shared;
using Domain.DI;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Shared;

public interface ISelectListFactory
{
    List<SelectListItem> GetEnumList<T>(
        bool removeUnderscores = false, 
        bool toUpper = false,
        bool doPascalSpacing = false) where T : Enum;
}

[AutoRegister]
public class SelectListFactory : ISelectListFactory
{
    public List<SelectListItem> GetEnumList<T>(
        bool removeUnderscores = false, 
        bool toUpper = false,
        bool doPascalSpacing = false) where T : Enum
    {
        var enumList = Enum.GetValues(typeof(T))
            .Cast<T>()
            .Where(e => Convert.ToInt32(e) != 0)
            .Select(e => new SelectListItem
            {
                Text  = e.GetDisplayName(removeUnderscores, toUpper, doPascalSpacing),
                Value = Convert.ToInt32(e).ToString()
            })
            .OrderBy(i => i.Text)
            .ToList();

        enumList.Insert(0, new SelectListItem { Text = "Choose...", Value = "" });
        return enumList;
    }
}
