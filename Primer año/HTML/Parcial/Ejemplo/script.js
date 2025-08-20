// Clase para gestionar usuarios
class User {
  constructor(name, email, password) {
    this.name = name;
    this.email = email;
    this.password = password;
  }
}

// Obtener datos de usuarios almacenados
function getUsers() {
  return JSON.parse(localStorage.getItem("users")) || [];
}

// Guardar usuarios en LocalStorage
function saveUser(user) {
  const users = getUsers();
  users.push(user);
  localStorage.setItem("users", JSON.stringify(users));
}

// Validar login
function validateLogin(email, password) {
  const users = getUsers();
  return users.find(user => user.email === email && user.password === password);
}

// Elementos del DOM
const loginFormContainer = document.getElementById("loginFormContainer");
const registerFormContainer = document.getElementById("registerFormContainer");

const loginForm = document.getElementById("loginForm");
const registerForm = document.getElementById("registerForm");

const loginErrorMessage = document.getElementById("loginErrorMessage");
const registerErrorMessage = document.getElementById("registerErrorMessage");

const switchToRegister = document.getElementById("switchToRegister");
const switchToLogin = document.getElementById("switchToLogin");

// Cambiar entre login y registro
switchToRegister.addEventListener("click", () => {
  loginFormContainer.classList.add("hidden");
  registerFormContainer.classList.remove("hidden");
});

switchToLogin.addEventListener("click", () => {
  registerFormContainer.classList.add("hidden");
  loginFormContainer.classList.remove("hidden");
});

// Manejar login
loginForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const email = document.getElementById("loginEmail").value;
  const password = document.getElementById("loginPassword").value;

  const user = validateLogin(email, password);

  if (user) {
    window.location.href = "dashboard.html";
  } else {
    loginErrorMessage.textContent = "Invalid email or password.";
  }
});

// registro
registerForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const name = document.getElementById("registerName").value;
  const email = document.getElementById("registerEmail").value;
  const password = document.getElementById("registerPassword").value;

  const existingUser = validateLogin(email, password);

  if (existingUser) {
    registerErrorMessage.textContent = "User already exists.";
  } else {
    const newUser = new User(name, email, password);
    saveUser(newUser);
    registerErrorMessage.textContent = "";
    alert("Registration successful! Please login.");
    switchToLogin.click();
  }
});
