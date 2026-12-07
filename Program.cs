using ORMApp.Controllers;
using ORMApp.Data;
using ORMApp.Services;
using ORMApp.Services.Interfaces;
using ORMApp.Helpers.DTOs.Students;

AppDbContext context = new();
//IBookService bookService = new BookService(context);

//BookController bc = new BookController(bookService);
//await bc.GetAll();


//IStudentService studentService = new StudentService(context);

IGroupService groupService = new GroupService(context);

var result = await groupService.GetAllAsync();

foreach (var item in result)
{
    Console.WriteLine($" Group : {item.Name}, Room : {item.Room.Name} ");
}

