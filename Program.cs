
using Generic;

DataList<Book> data = new();
Book book = new();
book.Name = "book1";
book.AuthorName = "Ramiz";
book.Id = 1;

data.Create(book);

Book book2 = new();
book2.Name = "book2";
book2.AuthorName = "Murad";
book2.Id = 2;

data.Create(book2);

Book book3 = new();
book3.Name = "book3";
book3.AuthorName = "Rashad";
book3.Id = 3;

data.Create(book3);

foreach (var item in data.GetAll())
{
    Console.WriteLine($"Name: {item.Name} | Author name: {item.AuthorName} | Id: {item.Id}|");
}

var res = data.GetById(1);

//Console.WriteLine(res.Name + "|" + res.AuthorName + "|" + res.Id);

data.Delete(2);


foreach (var item in data.GetAll())
{
    Console.WriteLine($"Name: {item.Name} | Author name: {item.AuthorName} | Id: {item.Id}");
}