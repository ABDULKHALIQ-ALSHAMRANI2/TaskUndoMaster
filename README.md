# TaskUndoMaster 💻

An interactive, robust, and beautifully stylized C# Console Application that manages daily tasks. It features an advanced state management system providing users with seamless **Undo** and **Redo** capabilities.

---

## 🛠️ Features

- **Dynamic Task Management:** Add and complete tasks effortlessly.
- **Full History Tracking:** Complete **Undo (Ctrl+Z style)** and **Redo (Ctrl+Y style)** mechanics.
- **Robust Input Validation:** Bulletproof protection against crashes and bad user inputs (`int.TryParse` with guard clauses).
- **Polished UI/UX:** Organized, color-coded terminal interfaces for easy tracking.

---

## ⚙️ How It Works Behind the Scenes

The core logic is powered by a highly efficient data structure design utilizing **one List** and **two Stacks**:

1. **`List<string>` (The Present):** Holds the current, active tasks.
2. **`Stack<string> stUndo` (The Past):** Stores deleted items. Pressing *Undo* pops from here and pushes back into the live list.
3. **`Stack<string> stRedo` (The Future):** Remembers undone actions. Pressing *Redo* cancels the undo, restoring history accurately.

> ⚡ **The Golden Rule:** Adding or deleting a task normally will instantly clear the Redo stack to preserve timeline integrity!

---

##  How to Run

1. Clone this repository to your local machine using `git clone`.
2. Open the solution file (`.sln`) in **Visual Studio**.
3. Press `Ctrl + F5` or click **Run** to compile and launch the interactive terminal interface.

---

### 🧑‍💻 Author
Developed with passion by **Fazza** 
