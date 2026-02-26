using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkWithFile.DataBase;

namespace WorkWithFile.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly FileStoreDbContext _store;
        public FileController(FileStoreDbContext store) {
        
        
            _store = store;
        }

        [HttpPost("upload")]

        public IActionResult UploadFile(IFormFile file) {

            var identificator = Guid.NewGuid();

            var memorystream = new MemoryStream();

            var req = new WorkWithFile.Entities.FileInfo()
            {

                FileIdentification = identificator,
                FileType = file.ContentType,
                FileName = file.FileName,
                Content = memorystream.ToArray()
            };
        

            _store.FileInfos.Add(req);
            _store.SaveChanges();

            return Ok(req);



        }


        [HttpGet("download")]

        public IActionResult Download(Guid Identificator)
        {
            var fromdb = _store.FileInfos.FirstOrDefault(i =>
            i.FileIdentificator);

            if (fromdb is null) return
        }
    }
}
