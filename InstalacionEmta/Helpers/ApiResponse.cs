namespace InstalacionEmta.Helpers
{
    public class ApiResponse<T>
    {
        public T Data { get; set; }
        public MetaData Meta { get; set; }
        public MetaData MetaData { get; internal set; }

        public ApiResponse(T data, MetaData meta)
        {
            Data = data;
            Meta = meta;
        }
    }
}
