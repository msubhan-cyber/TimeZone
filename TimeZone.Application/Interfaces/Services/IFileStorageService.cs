using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(Stream content, string fileName, string folder);   // returns the URL
        Task DeleteAsync(string url);
    }
}
