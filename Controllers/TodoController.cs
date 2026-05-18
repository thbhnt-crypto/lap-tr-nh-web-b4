using LapTrinhWebB4.Models;
using Microsoft.AspNetCore.Mvc;

namespace LapTrinhWebB4.Controllers;

public class TodoController : Controller
{
    private static readonly List<Todo> Todos =
    [
        new Todo { Id = 1, Name = "Đi chợ", IsCompleted = true },
        new Todo { Id = 2, Name = "Chơi thể thao", IsCompleted = false },
        new Todo { Id = 3, Name = "Chơi game", IsCompleted = false },
        new Todo { Id = 4, Name = "Học bài", IsCompleted = true }
    ];

    public IActionResult Index()
    {
        return View(Todos);
    }

    public IActionResult Details(int id)
    {
        Todo? todo = Todos.FirstOrDefault(item => item.Id == id);

        if (todo == null)
        {
            return NotFound();
        }

        return View(todo);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Todo todo)
    {
        if (Todos.Any(item => item.Id == todo.Id))
        {
            ModelState.AddModelError(nameof(todo.Id), "Mã công việc đã tồn tại");
        }

        if (!ModelState.IsValid)
        {
            return View(todo);
        }

        Todos.Add(todo);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        Todo? todo = Todos.FirstOrDefault(item => item.Id == id);

        if (todo == null)
        {
            return NotFound();
        }

        return View(todo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Todo todo)
    {
        Todo? currentTodo = Todos.FirstOrDefault(item => item.Id == todo.Id);

        if (currentTodo == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(todo);
        }

        currentTodo.Name = todo.Name;
        currentTodo.IsCompleted = todo.IsCompleted;

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        Todo? todo = Todos.FirstOrDefault(item => item.Id == id);

        if (todo != null)
        {
            Todos.Remove(todo);
        }

        return RedirectToAction(nameof(Index));
    }
}
