using Microsoft.EntityFrameworkCore;

namespace WebAppMVC89.Models
{
    public class Appdb : DbContext
    {
        //thrw child (appdb) --> parent prop dbcontext
        //1.est the connection with db
        //2.dbset 
        //3.pk
        //4.add 

        //db

        //server --> db --> table

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // my fun
            optionsBuilder.UseSqlServer("data Source=DESKTOP-3821QJB;Initial catalog=db_mvcKaveri;Integrated Security=true;trustservercertificate=true");
        }
       
        public DbSet<UsersModel> Users { get; set; }      // like  a table


    }
}
