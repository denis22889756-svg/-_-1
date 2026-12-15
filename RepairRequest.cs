namespace RepairWorkshop;

public class RepairRequest
{
    public int Id { get; set; }
    public string Client { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Device { get; set; } = "";
    public string Problem { get; set; } = "";
    public string Status { get; set; } = "Принята";
    public DateTime Created { get; set; } = DateTime.Today;
}
