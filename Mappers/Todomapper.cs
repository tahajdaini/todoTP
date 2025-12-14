using Todooo.Models;
using Todooo.ViewModel;

namespace Todooo.Mappers
{
    public class Todomapper
    {
        public static Todo GetTodoFromAddvm(TodoAddvm vm)
        {
           
            return new Todo
            {
                libele = vm.libele,
                discription = vm.discription,
                datelimite = vm.datelimite,
                statut = vm.statut,
            };
        }
    }
}
