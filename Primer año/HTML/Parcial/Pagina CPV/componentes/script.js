// Guardado de elementos
const loginFormCont = document.getElementById("loginFormCont");
const registerFormCont = document.getElementById("registerFormCont");

const loginErrorMessage = document.getElementById("loginErrorMessage");
const registerErrorMessage = document.getElementById("registerErrorMessage");

const switchRegister = document.getElementById("switchRegister");
const switchLogin = document.getElementById("switchLogin");

const loginForm = document.getElementById("loginForm");
const registerForm = document.getElementById("registerForm");

// Switch entre login y registro, con ayuda de chatgpt
switchRegister.addEventListener("click", () => {    //Selecciona el boton para el cambio entre login y registro
  loginFormCont.classList.add("hidden");            // Oculta el formulario de inicio de sesión
  registerFormCont.classList.remove("hidden");      // Muestra el formulario de registro
});

switchLogin.addEventListener("click", () => {
  registerFormCont.classList.add("hidden");
  loginFormCont.classList.remove("hidden");
});

// Clase 
class User {
  constructor(nom, email, pass) {
    this.nom = nom;
    this.email = email;
    this.pass = pass;
  }
}

// Registro
registerForm.addEventListener("submit", (e) => {
  e.preventDefault();                                         // Evita que la página se recargue
  const nom = document.getElementById("nombreReg").value;
  const email = document.getElementById("emailReg").value;
  const pass = document.getElementById("passReg").value;

  const usEx = validLog(email, pass);

  if (usEx) {
    registerErrorMessage.textContent = "El usuario ya está registrado";
  } else {
    const newUser = new User(nom, email, pass);
    guardado(newUser);
    registerErrorMessage.textContent = "";
    alert("¡Registro exitoso! Inicie sesion");
    switchLogin.click();
  }
});

// Login
loginForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const email = document.getElementById("emailLog").value;
  const pass = document.getElementById("passLog").value;

  const user = validLog(email, pass);

  if (user) {
    window.location.href = "menu.html";
  } else {
    loginErrorMessage.textContent = "Email o contraseña invalido";
  }
});

// Obtener datos de usuarios almacenados
function getUsers() {
  return JSON.parse(localStorage.getItem("users")) || [];
}

// Validar login
function validLog(email, pass) {
  const users = getUsers();
  return users.find(user => user.email === email && user.pass === pass);
}

// Guardar usuarios en LocalStorage
function guardado(user) {
  const users = getUsers();
  users.push(user);
  localStorage.setItem("users", JSON.stringify(users));
}

