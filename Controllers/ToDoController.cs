using Microsoft.AspNetCore.Mvc;
using ToDoApp.Models;

public class ToDoController : Controller
{
    // GET: /ToDo/Index
    // This is the first page the user sees to enter their name.
    public IActionResult Index()
    {
        return View();
    }

    // POST: /ToDo/Index
    // This action handles the form submission from the Index page.
    [HttpPost]
    public IActionResult Index(string userName)
    {
        if (string.IsNullOrEmpty(userName))
        {
            ViewBag.Error = "Please enter your name.";
            return View();
        }
        // Store the user's name in the session.
        HttpContext.Session.SetString("UserName", userName);
        return RedirectToAction("Main");
    }

    // GET: /ToDo/Main
    // This page shows the main menu options.
    public IActionResult Main()
    {
        var userName = HttpContext.Session.GetString("UserName");
        if (string.IsNullOrEmpty(userName))
        {
            // If the name is not in the session, redirect back to the start.
            return RedirectToAction("Index");
        }
        ViewBag.UserName = userName;
        return View();
    }

    // GET: /ToDo/All
    // Displays all To-Do items.
    public IActionResult All()
    {
        var todos = HttpContext.Session.GetObjectFromJson<List<ToDoItem>>("ToDoList") ?? new List<ToDoItem>();
        return View(todos);
    }

    // GET: /ToDo/Favorites
    // Displays only the To-Do items marked as favorite.
    public IActionResult Favorites()
    {
        var allTodos = HttpContext.Session.GetObjectFromJson<List<ToDoItem>>("ToDoList") ?? new List<ToDoItem>();
        var favoriteTodos = allTodos.Where(t => t.IsFavorite).ToList();
        return View(favoriteTodos);
    }

    // GET: /ToDo/Add
    // Shows the form to add a new To-Do item.
    public IActionResult Add()
    {
        return View();
    }

    // POST: /ToDo/Add
    // Handles adding the new To-Do item to the session list.
    [HttpPost]
    public IActionResult Add(string description)
    {
        if (string.IsNullOrEmpty(description))
        {
            ViewBag.Error = "Description cannot be empty.";
            return View();
        }

        var todos = HttpContext.Session.GetObjectFromJson<List<ToDoItem>>("ToDoList") ?? new List<ToDoItem>();

        // Create a new ToDoItem with a unique ID.
        var newToDo = new ToDoItem
        {
            Id = todos.Count > 0 ? todos.Max(t => t.Id) + 1 : 1,
            Description = description,
            IsDone = false,
            IsFavorite = false
        };

        todos.Add(newToDo);
        HttpContext.Session.SetObjectAsJson("ToDoList", todos);

        return RedirectToAction("All");
    }

    // GET: /ToDo/ToggleFavorite/{id}
    // Toggles the favorite status of a specific item.
    public IActionResult ToggleFavorite(int id)
    {
        var todos = HttpContext.Session.GetObjectFromJson<List<ToDoItem>>("ToDoList") ?? new List<ToDoItem>();
        var todo = todos.FirstOrDefault(t => t.Id == id);

        if (todo != null)
        {
            todo.IsFavorite = !todo.IsFavorite;
            HttpContext.Session.SetObjectAsJson("ToDoList", todos);
        }

        // Redirect back to the referring URL (e.g., "All" or "Favorites" page).
        string referringUrl = Request.Headers["Referer"].ToString();
        if (!string.IsNullOrEmpty(referringUrl))
        {
            return Redirect(referringUrl);
        }

        return RedirectToAction("All");
    }
}
