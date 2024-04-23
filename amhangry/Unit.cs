using System.ComponentModel.DataAnnotations;

public enum Unit
{
    Gram,
    Kilogram,
    Milliliter,
    Liter
}

public class UnitEntity
{
    public int UnitEntityId { get; set; }
    
    public Unit Unit { get; set; }

    private UnitEntity(){}

    public UnitEntity(Unit unit){
        Unit = unit;
    }
}