using Nerilo.Domain.Models;

namespace Nerilo.Core.Abstractions
{
    public interface ISignatureVerifier
    {
        SignatureResult Verify(string filePath);
    }
}