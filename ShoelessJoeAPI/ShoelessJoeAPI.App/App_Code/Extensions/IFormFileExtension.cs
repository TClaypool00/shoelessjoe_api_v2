namespace ShoelessJoeAPI.App.App_Code.Extensions
{
    public static class IFormFileExtension
    {
        public static async Task<byte[]> GetByteArray(this IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            return ms.ToArray();
        }
    }
}
