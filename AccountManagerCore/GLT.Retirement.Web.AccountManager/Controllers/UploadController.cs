using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SqlSugar;
using System.IO;
using Test.Retirement.IServices.AccountManager.SysManager;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class UploadController : BaseController
    {
        #region 注入

        private readonly string _tempFolderPath;

        private readonly long _maxFileSize;

        private readonly ILogger<UploadController> _logger;

        private readonly IWebHostEnvironment _environment;
        private readonly string _uploadPath;
        private readonly string _chunkPath;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger"> </param>
        /// <param name="options"> </param>
        public UploadController(ILogger<UploadController> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            // 使用应用程序根目录下的Uploads文件夹
            _uploadPath = Path.Combine(AppContext.BaseDirectory, "Uploads");
            _chunkPath = Path.Combine(AppContext.BaseDirectory, "Uploads", "chunks");

            // 确保上传目录和分片目录存在
            Directory.CreateDirectory(_uploadPath);
            Directory.CreateDirectory(_chunkPath);
        }

        #endregion 注入

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 上传附件
        /// </summary>
        /// <param name="ModuleName"> 模块名称 </param>
        /// <param name="FunctionName"> 文件 </param>
        /// <param name="file"> 文件 </param>
        /// <param name="TokenUserID"> 当前用户ID </param>
        /// <returns> </returns>
        [HttpPost]
        public async Task<IActionResult> UploadFiles([FromForm] List<IFormFile> file, string? TokenUserID)
        {
            try
            {
                List<string> filesStr = new List<string>();
                foreach (var item in file)
                {
                    if (item == null || item.Length == 0)
                    {
                        return BadRequest("请选择文件~");
                    }

                    string newName = @"/Uploads/" + item.FileName;
                    string path = AppContext.BaseDirectory;
                    if (!Directory.Exists(path + newName))
                    {
                        Directory.CreateDirectory(path + "/Uploads/");
                    }
                    using (var stream = new FileStream(path + newName, FileMode.Create))
                    {
                        try
                        {
                            item.CopyTo(stream);
                            filesStr.Add(newName);
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
                return Success(filesStr);
            }
            catch (Exception ex)
            {
                _logger.LogInformation("上传附件异常：" + ex);
                return BadResult("上传异常:" + ex.Message);
            }
        }

        /// <summary>
        /// 上传附件
        /// </summary>
        /// <param name="ModuleName"> 模块名称 </param>
        /// <param name="FunctionName"> 文件 </param>
        /// <param name="formFiles"> 文件 </param>
        /// <param name="TokenUserID"> 当前用户ID </param>
        /// <returns> </returns>
        [HttpPost]
        public async Task<IActionResult> UploadVersionFiles([FromForm] List<IFormFile> file)
        {
            try
            {
                List<string> filesStr = new List<string>();

                // 验证文件是否存在
                //if (file == null || file.Length == 0)
                //{
                //    return BadRequest("未接收到有效文件");
                //}

                ////每次上传需要删除当前压缩包

                //string newName = @"/Uploads/NewPro.zip";
                //string path = AppContext.BaseDirectory;
                //if (!Directory.Exists(path + newName))
                //{
                //    Directory.CreateDirectory(path + "/Uploads/");
                //}
                //if (System.IO.File.Exists(path + "\\" + newName))
                //{
                //    System.IO.File.Delete(path + "\\" + newName);
                //}
                //using (var stream = new FileStream(path + newName, FileMode.Create))
                //{
                //    try
                //    {
                //        await file.CopyToAsync(stream);
                //    }
                //    catch (Exception)
                //    {
                //    }
                //}

                foreach (var item in file)
                {
                    if (item == null || item.Length == 0)
                    {
                        return BadRequest("请选择文件~");
                    }

                    //每次上传需要删除当前压缩包

                    string newName = @"/Uploads/NewPro.zip";
                    string path = AppContext.BaseDirectory;
                    if (!Directory.Exists(path + newName))
                    {
                        Directory.CreateDirectory(path + "/Uploads/");
                    }
                    if (System.IO.File.Exists(path + "\\" + newName))
                    {
                        System.IO.File.Delete(path + "\\" + newName);
                    }
                    using (var stream = new FileStream(path + newName, FileMode.Create))
                    {
                        try
                        {
                            item.CopyTo(stream);
                            filesStr.Add(newName);
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
                return Success(filesStr);
            }
            catch (Exception ex)
            {
                _logger.LogInformation("上传附件异常：" + ex);
                return BadResult("上传异常:" + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> FileSave([FromForm] IFormFile file, [FromForm] string chunk, [FromForm] string chunks, [FromForm] string name)
        {
            //string Pat = string.Empty;
            //string fileName = string.Empty;
            //var date = Request;
            //var files = Request.Form.Files;
            //long size = files.Sum(f => f.Length);
            //string webRootPath = env.WebRootPath;
            //string contentRootPath = env.ContentRootPath;
            //var webSiteUrl = "";
            //foreach (var formFile in files)
            //{
            //    if (formFile.Length > 0)
            //    {
            //        string fileExt = Path.GetExtension(formFile.FileName); //文件扩展名，不含“.”
            //        fileName = formFile.FileName + "&";
            //        long fileSize = formFile.Length; //获得文件大小，以字节为单位
            //        string newFileName = "NewPro555" + fileExt; //随机生成新的文件名
            //        webSiteUrl = $"Uploads{Path.DirectorySeparatorChar}";
            //        var filePath = Path.Combine(env.WebRootPath, webSiteUrl);
            //        filePath = Path.Combine(filePath, newFileName);

            //        Pat = webSiteUrl + newFileName + "&";
            //        using (var stream = new FileStream(filePath, FileMode.Create))
            //        {
            //            await formFile.CopyToAsync(stream);
            //        }
            //    }
            //}
            //return this.Success(new { filePath = Pat, FileName = fileName });
            FileStream stream = null;
            try
            {
                 string path = AppContext.BaseDirectory; ;
                 string _uploadPath= path + "/Uploads/";
                // 检查文件是否存在
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { success = false, message = "请选择要上传的文件" });
                }

                // 检查文件类型
                var fileName = file.FileName.ToLower();
                if (!fileName.EndsWith(".zip"))
                {
                    return BadRequest(new { success = false, message = "只支持ZIP格式的文件" });
                }

                // 检查文件大小 (200MB限制)
                if (file.Length > 200 * 1024 * 1024)
                {
                    return BadRequest(new { success = false, message = "文件大小不能超过200MB" });
                }
                // 判断是否为分片上传
                if (!string.IsNullOrEmpty(chunk) && !string.IsNullOrEmpty(chunks))
                {
                    // 分片上传处理
                    return await HandleChunkUpload(file, fileName, int.Parse(chunk), int.Parse(chunks));
                }
                else
                {
                    // 普通上传处理
                    return await HandleNormalUpload(file, fileName);
                }
                // 生成唯一文件名
                var uniqueFileName = $"NewPro.zip";
                var filePath = Path.Combine(_uploadPath, uniqueFileName);

                // 保存文件
                stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
                await file.CopyToAsync(stream);
                // 立即关闭流
                stream.Close();
                stream = null;
                // 返回成功响应
                return Ok(new
                {
                    success = true,
                    message = "文件上传成功",
                    fileName = file.FileName,
                    fileSize = file.Length,
                    filePath = filePath
                });
            }
            catch (Exception ex)
            {
                // 记录错误日志
                // _logger.LogError(ex, "文件上传失败");

                return StatusCode(500, new
                {
                    success = false,
                    message = $"文件上传失败: {ex.Message}"
                });
            }
        }
        /// <summary>
        /// 处理分片上传
        /// </summary>
        private async Task<IActionResult> HandleChunkUpload(IFormFile file, string fileName, int chunk, int chunks)
        {
            string chunkFileName = $"{fileName}.part{chunk}";
            string chunkFilePath = Path.Combine(_chunkPath, chunkFileName);

            try
            {
                // 保存分片文件
                using (var stream = new FileStream(chunkFilePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                {
                    await file.CopyToAsync(stream);
                }

                // 如果是最后一个分片，则合并文件
                if (chunk == chunks - 1)
                {
                    return await MergeChunks(fileName, chunks);
                }
                else
                {
                    return Ok(new
                    {
                        success = true,
                        message = $"分片 {chunk + 1}/{chunks} 上传成功",
                        chunk = chunk,
                        chunks = chunks
                    });
                }
            }
            catch (Exception ex)
            {
                // 清理分片文件
                if (System.IO.File.Exists(chunkFilePath))
                {
                    try { System.IO.File.Delete(chunkFilePath); } catch { }
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = $"分片上传失败: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// 合并分片文件
        /// </summary>
        private async Task<IActionResult> MergeChunks(string fileName, int chunks)
        {
            string uniqueFileName = $"NewPro.zip";
            string filePath = Path.Combine(_uploadPath, uniqueFileName);
            FileStream outputStream = null;
            long totalSize = 0;

            try
            {
                // 创建输出文件
                outputStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);

                // 合并所有分片
                for (int i = 0; i < chunks; i++)
                {
                    string chunkFileName = $"{fileName}.part{i}";
                    string chunkFilePath = Path.Combine(_chunkPath, chunkFileName);

                    if (!System.IO.File.Exists(chunkFilePath))
                    {
                        throw new Exception($"分片文件 {chunkFileName} 不存在");
                    }

                    // 读取分片并写入目标文件
                    using (var chunkStream = new FileStream(chunkFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        await chunkStream.CopyToAsync(outputStream);
                        totalSize += chunkStream.Length;
                    }

                    // 删除分片文件
                    System.IO.File.Delete(chunkFilePath);
                }

                outputStream.Close();

                // 返回成功响应
                return Ok(new
                {
                    success = true,
                    message = "文件上传成功",
                    fileName = fileName,
                    fileSize = totalSize,
                    filePath = filePath
                });
            }
            catch (Exception ex)
            {
                // 清理操作
                if (outputStream != null)
                {
                    try { outputStream.Close(); } catch { }
                }

                if (System.IO.File.Exists(filePath))
                {
                    try { System.IO.File.Delete(filePath); } catch { }
                }

                // 清理所有分片文件
                for (int i = 0; i < chunks; i++)
                {
                    string chunkFileName = $"{fileName}.part{i}";
                    string chunkFilePath = Path.Combine(_chunkPath, chunkFileName);
                    if (System.IO.File.Exists(chunkFilePath))
                    {
                        try { System.IO.File.Delete(chunkFilePath); } catch { }
                    }
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = $"文件合并失败: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// 处理普通上传
        /// </summary>
        private async Task<IActionResult> HandleNormalUpload(IFormFile file, string fileName)
        {
            string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            string filePath = Path.Combine(_uploadPath, uniqueFileName);

            try
            {
                // 保存文件
                using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                {
                    await file.CopyToAsync(stream);
                }

                // 返回成功响应
                return Ok(new
                {
                    success = true,
                    message = "文件上传成功",
                    fileName = fileName,
                    fileSize = file.Length,
                    filePath = filePath
                });
            }
            catch (Exception ex)
            {
                // 清理文件
                if (System.IO.File.Exists(filePath))
                {
                    try { System.IO.File.Delete(filePath); } catch { }
                }

                return StatusCode(500, new
                {
                    success = false,
                    message = $"文件上传失败: {ex.Message}"
                });
            }
        }
    }

    public class FileUploadOptions
    {
        public string TempFolderPath { get; set; } = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        public long MaxFileSize { get; set; } = 100 * 1024 * 1024; // 默认100MB
    }
}