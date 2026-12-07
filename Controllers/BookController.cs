using ORMApp.Data;
using ORMApp.Models;
using ORMApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ORMApp.Controllers
{
    internal class BookController
    {
        private readonly IBookService _bookService;
        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task ExecuteCreate()
        {
            Console.WriteLine("Add book name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Add book color: ");
            string color = Console.ReadLine();

            await _bookService.CreateAsync(new Book
            {
                Name = name,
                Color = color
            });

            Console.WriteLine("Success created");
        }

        public async Task GetAll()
        {
            var books = await _bookService.GetAllAsync();
            foreach (var item in books)
            {
                Console.WriteLine(item.Name + " " + item.Color);
            }
        }
    }
}
