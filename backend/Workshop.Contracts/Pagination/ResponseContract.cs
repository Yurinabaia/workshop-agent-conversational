namespace Workshop.Contracts.Pagination
{
  public class ResponseContract<T>(T data)
  {
    public T Data { get; set; } = data;
  }
}
