using UserNameSpace;

namespace AmHangryUI.ViewModels;

using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;

public class IngredientDisplayViewModel : ViewModelBase
{
    private Ingredient _ingredient = null!;

    public Ingredient Ingredient
    {
        get => _ingredient;
        set => _ingredient = value;
    }

    private string _ingredientStringUnit = null!;

    public string IngredientStringUnit
    {
        get => _ingredientStringUnit;
        set => _ingredientStringUnit = value;
    }

    public IngredientDisplayViewModel(Ingredient ingredient)
    {
        _ingredient = ingredient;
        IngredientStringUnit = ingredient.UnitEntity.ToString();
    }
}