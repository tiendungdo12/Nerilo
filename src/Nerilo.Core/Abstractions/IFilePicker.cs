using System.Threading.Tasks;

namespace Nerilo.Core.Abstractions
{
    public interface IFilePicker
    {
        Task<string?> PickFileAsync();
    }
}