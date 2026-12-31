async function loadProjects() {
  const response = await fetch("http://localhost:5155/projects");
  const projects = await response.json();

  // id = projects
  const div = document.querySelector("#projects");

  for (const project of projects) {
    const newArticle = document.createElement("article");

    const name = document.createElement("h2");
    name.textContent = project.name;

    const description = document.createElement("p");
    description.textContent = project.description;

    const stack = document.createElement("p");
    stack.textContent = project.stack;

    newArticle.append(name, description, stack);
    div.append(newArticle);
  }
}
loadProjects();
