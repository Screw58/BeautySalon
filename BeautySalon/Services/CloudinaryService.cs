using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace BeautySalon.Services
{
    public class CloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService()
        {
            var account = new Account(
                ClassConst.CloudinaryCloudName,
                ClassConst.CloudinaryApiKey,
                ClassConst.CloudinaryApiSecret);

            _cloudinary = new Cloudinary(account);
        }

        public async Task<string> UploadImageAsync(
            IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return string.Empty;
            }

            await using var stream =
                file.OpenReadStream();

            var uploadParams =
                new ImageUploadParams
                {
                    File =
                        new FileDescription(
                            file.FileName,
                            stream),

                    Folder = "BeautySalon"
                };

            var result =
                await _cloudinary.UploadAsync(uploadParams);

            return result.SecureUrl.AbsoluteUri;
        }

    }
}
