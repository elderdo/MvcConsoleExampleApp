# Refactor

Organize your refactored code into standard MVC and Data layer folders (Models/, Repositories/, Views/, Controllers/, Routing/) where each folder name directly defines its namespace segment.
Doing the refactoring yourself is a great way to solidify how the generic constraints (IEntity`<TId>` and IRepository<T, TId>) wire together across files.

1. Recommended Folder & File Structure

   Assuming your project and root namespace are named PersonApp (adjust to match your .csproj name), break your #region blocks out like this:
   text
   PersonApp/
   ├── Program.cs // Composition root only (setup & Run)
   ├── Models/
   │ ├── IEntity.cs // IEntity<TId>
   │ └── Person.cs // Person : IEntity<int>
   ├── Repositories/
   │ ├── IRepository.cs // IRepository<T, TId>
   │ └── InMemoryRepository.cs // InMemoryRepository<T, TId>
   ├── Views/
   │ ├── MessageView.cs // Banners, prompts, status messages
   │ └── PersonView.cs // Person tables and detail output
   ├── Controllers/
   │ └── PersonController.cs // Action methods (List, Add, Show, Delete)
   └── Routing/ // (Or keep inside Controllers/)
   ├── AppCommand.cs // Enum + [Description] attributes
   ├── CommandExtensions.cs // Reflection helpers for AppCommand
   └── CommandRouter.cs // Command parsing & route dictionary
   Use code with caution.
   (Note: Keep Program.cs as top-level statements without a namespace wrapper, as it serves as the entry point).

2. How Namespaces Map to Folders

   Yes—in modern .NET, namespaces mirror your folder path appended to your project's root namespace (RootNamespace.FolderName).
   Use file-scoped namespaces (ending with a semicolon instead of curly braces) at the top of every new file to avoid indenting the entire file:

   Folder Path File-Scoped Namespace Declaration
   Models/Person.cs namespace PersonApp.Models;
   Repositories/IRepository.cs namespace PersonApp.Repositories;
   Views/MessageView.cs namespace PersonApp.Views;
   Controllers/PersonController.cs namespace PersonApp.Controllers;
   Routing/CommandRouter.cs namespace PersonApp.Routing;

   When one folder needs types from another (for example, PersonController needs Person and IRepository), add using PersonApp.Models; and using PersonApp.Repositories; at the top—or press Ctrl + . in Visual Studio to add them automatically.

3. How Visual Studio 2026 Helps You Refactor

   Visual Studio 2026 has built-in refactoring tools that do the heavy lifting while you drive:
   - Move Type to Matching File (Fastest):
     1. Create your target folders first in Solution Explorer (Right-click Project -> Add -> New Folder).
     2. In Program.cs, place your cursor on a class or interface name (e.g., Person or IRepository).
     3. Press Ctrl + . (Quick Actions and Refactorings) and select "Move type to Person.cs".
     4. Drag the newly created .cs file into the appropriate folder (e.g., Models/).
   - Sync Namespaces Across the Project:
     Once you have dragged your files into their new folders, right-click the Project node in Solution Explorer and select Sync Namespaces. Visual Studio will automatically rewrite the namespace declarations inside every file to match its folder path and update all using statements across the project.
   - Extract Method / File Cleanup:
     After moving types out, press Ctrl + K, Ctrl + E (Code Cleanup) in Program.cs to remove unused using directives left behind.
