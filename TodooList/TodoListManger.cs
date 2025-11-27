using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Office2019.Excel.RichData2;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Text;
namespace TodooList
{
    public class TodoListManger
    {
        static List<TodoItem> todoItems = new List<TodoItem>()
{
    new TodoItem()
    {
        Id = 1,
        Title = "Learn C# Basics",
        Description = "Practice variables, loops, and methods",
        IsCompleted = false,
        CreatedAt = DateTime.Now
    },
    new TodoItem()
    {
        Id = 2,
        Title = ".NET Console Project",
        Description = "Build Todo List application",
        IsCompleted = true,
        CreatedAt = DateTime.Now
    },
    new TodoItem()
    {
        Id = 3,
        Title = "Read about OOP",
        Description = "Understand Encapsulation, Inheritance, Polymorphism",
        IsCompleted = false,
        CreatedAt = DateTime.Now
    }
};

        public static List<TodoItem> TodoItems { get => todoItems; }

        public static void AddToList()
        {
            todoItems.Add(new TodoItem
            {
                Id = todoItems.Count+1,
                Title = Console.ReadLine()!,
                CreatedAt = DateTime.Now,
                Description = Console.ReadLine()!
            });
        }
        public static void ShowAllTasks(List<TodoItem> todoItems)
        {
            string Status = "";
            foreach (var todos in todoItems)
            {
                Console.WriteLine($"ID :   {todos.Id}");
                Console.WriteLine($"Title : {todos.Title}");
                Console.WriteLine($"Description :  {todos.Description}");
                Status = (todos.IsCompleted) ? "Completed" : "Not Completed";
                Console.WriteLine($"Status : {Status}");
                Console.WriteLine($"Date {todos.CreatedAt}");
                Console.WriteLine("-------------------------");
            }
        }
        public static void AddTask(TodoItem item)
        {
            if (item != null)
                TodoItems.Add(item);
        }
        public static void DeleteTask(int taskId)
        {
           var todo= todoItems.FirstOrDefault(todo=>todo.Id==taskId);
            if (todo != null)
            {
                todoItems.Remove(todo);
                Console.WriteLine("Task delete successfuly");
            }
            else Console.WriteLine("Task not found ");
        }

        public static void UpdateTask(int taskId,TodoItem todoItem)
        {
            var todo= todoItems.FirstOrDefault( todo=>todo.Id==taskId);
            if (todo!=null)
            {
                todo.Title = todoItem.Title;
                todo.Description = todoItem.Description;
            }

        }
        public static List<TodoItem> SearchTask(string Text)
        {
            var list = new List<TodoItem>();
            if(!string.IsNullOrEmpty(Text))
            for (int i = 0; i < TodoItems.Count; i++)
            {
                    if (todoItems[i].Title.ToLower().Contains(Text.ToLower()) || todoItems[i].Description.ToLower().Contains(Text.ToLower()))
                {
                    list.Add(todoItems[i]);
                }
            }
            return list;
        }
        public static void SaveToExcel(string Path)
        {
            using (var document = SpreadsheetDocument.Create(Path, SpreadsheetDocumentType.Workbook))
            {
                var workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();
                var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                var sheetData = new SheetData();
                worksheetPart.Worksheet = new Worksheet(sheetData);
                //RelationShip between sheet and sheetdata
                var sheets = workbookPart.Workbook.AppendChild(new Sheets());
                var sheet = new Sheet()
                {
                    Id = workbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = "Todo List"
                };
                sheets.Append(sheet);
                Row headerRow = new Row();
                string[] headers = { "ID", "Title", "Description", "Status", "CreatedAt" };
                foreach (var header in headers)
                {
                    Cell cell = new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(header)
                    };
                    headerRow.Append(cell);
                }
                sheetData.Append(headerRow);

                foreach (var todo in TodoListManger.TodoItems)
                {
                    Row row = new Row();

                    Cell idCell = new Cell
                    {
                        DataType = CellValues.Number,
                        CellValue = new CellValue(todo.Id.ToString())
                    };
                    Cell titleCell = new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(todo.Title)
                    };
                    Cell descCell = new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(todo.Description)
                    };
                    Cell statusCell = new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(todo.IsCompleted ? "Completed" : "Not Completed")
                    };
                    Cell dateCell = new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(todo.CreatedAt.ToString("yyyy-MM-dd HH:mm"))
                    };

                    row.Append(idCell, titleCell, descCell, statusCell, dateCell);
                    sheetData.Append(row);
                }

                worksheetPart.Worksheet.Save();
                workbookPart.Workbook.Save();

                Console.WriteLine($" Excel File Created Successfully at: {Path}");
            }
        }


        }
}
