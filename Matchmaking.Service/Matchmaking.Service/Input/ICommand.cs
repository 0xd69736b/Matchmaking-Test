using System.Threading.Tasks;

namespace Matchmaking.Service.Input
{
    internal interface ICommand
    {
        Task Execute();
    }
}
