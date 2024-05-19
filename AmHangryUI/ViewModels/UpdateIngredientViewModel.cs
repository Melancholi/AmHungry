using System;
using Humanizer;
using ReactiveUI;

namespace AmHangryUI.ViewModels
{
    public class UpdateIngredientViewModel : ViewModelBase
    {
        private Ingredient _ingredient = null!;
        public Ingredient Ingredient
        {
            get => _ingredient;
            set => this.RaiseAndSetIfChanged(ref _ingredient, value);
        }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        private string _category = string.Empty;
        public string Category
        {
            get => _category;
            set => this.RaiseAndSetIfChanged(ref _category, value);
        }

        private string _protein = string.Empty;
        public string Protein
        {
            get => _protein;
            set => this.RaiseAndSetIfChanged(ref _protein, value);
        }

        private string _fat = string.Empty;
        public string Fat
        {
            get => _fat;
            set => this.RaiseAndSetIfChanged(ref _fat, value);
        }

        private string _carbs = string.Empty;
        public string Carbs
        {
            get => _carbs;
            set => this.RaiseAndSetIfChanged(ref _carbs, value);
        }

        private string _cost = string.Empty;
        public string Cost
        {
            get => _cost;
            set => this.RaiseAndSetIfChanged(ref _cost, value);
        }

        private string _amount = string.Empty;
        public string Amount
        {
            get => _amount;
            set => this.RaiseAndSetIfChanged(ref _amount, value);
        }

        private string _ingUnit = string.Empty;
        public string IngUnit
        {
            get => _ingUnit;
            set => this.RaiseAndSetIfChanged(ref _ingUnit, value);
        }

        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }

        private IngredientController _ingredientController = null!;
        public IngredientController IngredientController
        {
            get => _ingredientController;
            set => _ingredientController = value;
        }

        public UpdateIngredientViewModel(Ingredient ingredient, IngredientController ingredientController)
        {
            Ingredient = ingredient;
            IngredientController = ingredientController;
            Name = ingredient.Name;
            Category = ingredient.Category;
            Protein = ingredient.Protein.ToString();
            Fat = ingredient.Fat.ToString();
            Carbs = ingredient.Carbs.ToString();
            Cost = ingredient.Cost.ToString();
            Amount = ingredient.Amount.ToString();
            IngUnit = ingredient.UnitEntity.ToString();

            Confirm = ReactiveCommand.Create(ExecuteConfirm);
            Cancel = ReactiveCommand.Create(ExecuteCancel);
        }

        private void ExecuteConfirm()
        {
            if (UpdateIngredient())
            {
                Message = "Ingredient updated successfully!";
            }
            else
            {
                // Error message is already set in the UpdateIngredient method
            }
        }

        private void ExecuteCancel()
        {
            // Logic for cancel operation, if needed
        }

        public bool UpdateIngredient()
        {
            try
            {
                if (string.IsNullOrEmpty(Name))
                {
                    throw new ArgumentException("Ingredient Name cannot be empty.");
                }

                // Validate and convert protein
                if (!int.TryParse(Protein, out int proteinValue))
                {
                    throw new ArgumentException("Invalid Protein value. Make sure it is not empty or a string!");
                }

                // Validate and convert fat
                if (!int.TryParse(Fat, out int fatValue))
                {
                    throw new ArgumentException("Invalid Fat value. Make sure it is not empty or a string!");
                }

                // Validate and convert carbs
                if (!int.TryParse(Carbs, out int carbsValue))
                {
                    throw new ArgumentException("Invalid Carbs value. Make sure it is not empty or a string!");
                }

                if (!double.TryParse(Cost, out double costValue))
                {
                    throw new ArgumentException("Invalid Cost value. Make sure it is not empty or a string!");
                }

                if (!double.TryParse(Amount, out double amountValue))
                {
                    throw new ArgumentException("Invalid Amount value. Make sure it is not empty or a string!");
                }

                UnitEntity unit = new UnitEntity();
                if (IngUnit == "Gram")
                {
                    unit.UnitEntityId = 1;
                    unit.Unit = Unit.Gram;
                }
                else if (IngUnit == "Kilogram")
                {
                    unit.UnitEntityId = 2;
                    unit.Unit = Unit.Kilogram;
                }
                else if (IngUnit == "Milliliter")
                {
                    unit.UnitEntityId = 3;
                    unit.Unit = Unit.Milliliter;
                }
                else if (IngUnit == "Liter")
                {
                    unit.UnitEntityId = 4;
                    unit.Unit = Unit.Liter;
                }
                else
                {
                    throw new ArgumentException("Invalid Unit value, try 'Gram', 'Kilogram', 'Milliliter' or 'Liter'");
                }

                UnitEntity unitToUpdate = IngredientController.ReturnExistingEntitiyUnit(unit.Unit);

                IngredientController.UpdateCurrentIngredientName(Name, Ingredient);
                IngredientController.UpdateIngredientCategory(Category, Ingredient);
                IngredientController.UpdateIngredientProtein(proteinValue, Ingredient);
                IngredientController.UpdateIngredientFat(fatValue, Ingredient);
                IngredientController.UpdateIngredientCarbs(carbsValue, Ingredient);
                IngredientController.UpdateIngredientCost(costValue, Ingredient);
                IngredientController.UpdateIngredientAmount(amountValue, Ingredient);
                IngredientController.UpdateIngredientUnit(unitToUpdate, Ingredient);

                return true;
            }
            catch (ArgumentException e)
            {
                Message = e.Message;
                return false;
            }
        }
    }
}