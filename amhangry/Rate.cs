public class Rate
{
    public int RateId { get; set; }
    public double Value { get; set; }
    public string RatedBy { get; set; }

    public Rate(string ratedBy,double value)
    {
        RatedBy = ratedBy;
        Value = value;
    }
}
