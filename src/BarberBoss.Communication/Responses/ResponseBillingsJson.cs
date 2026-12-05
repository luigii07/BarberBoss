namespace BarberBoss.Communication.Responses;

public class ResponseBillingsJson : ResponsePaginatedJson
{
    public List<ResponseShortBillingJson> Billings { get; set; } = [];
}
