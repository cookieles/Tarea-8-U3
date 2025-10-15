using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Front_Login.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Front_Login.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly HttpClient _httpClient;
        private string Url_API = "http://localhost:8080/api/Usuario"; // URL base de tu API

        public UsuariosController()
        {
            _httpClient = new HttpClient();
        }

        // ========== LISTAR USUARIOS ==========
        public async Task<IActionResult> Index()
        {
            var usuarios = await GetUsuariosAsync();
            return View(usuarios);
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            string url_api = Url_API + "/usuario";
            List<Usuario> usuarios = new List<Usuario>();

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url_api);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }

            return usuarios;
        }

        // ========== OBTENER ROLES ==========
        public async Task<List<Roles>> ObtenerRoles()
        {
            string url = Url_API + "/api/roles";
            List<Roles> roles = new List<Roles>();

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    roles = JsonConvert.DeserializeObject<List<Roles>>(json);
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
            return roles;
        }

        // ========== CREAR USUARIO ==========
        public async Task<IActionResult> Create()
        {
            ViewBag.Roles = await ObtenerRoles();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (usuario == null)
            {
                ViewBag.Error = "Los datos no pueden ser vacíos";
                ViewBag.Roles = await ObtenerRoles();
                return View();
            }

            usuario.Estado = "Activo";
            string apiUrl = Url_API + "/usuario";
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Error = "Error al registrar los datos";
            }

            ViewBag.Roles = await ObtenerRoles();
            return View(usuario);
        }

        // ========== EDITAR USUARIO ==========
        // GET
        public async Task<IActionResult> Edit(int id)
        {
            string url = $"{Url_API}/usuario/{id}";
            Usuario usuario = new Usuario();

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    usuario = JsonConvert.DeserializeObject<Usuario>(json);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            ViewBag.Roles = await ObtenerRoles();
            return View(usuario);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Edit(Usuario usuario)
        {
            if (usuario == null)
            {
                ViewBag.Error = "Los datos no pueden ser vacíos";
                return View();
            }

            string url = $"{Url_API}/usuario/{usuario.IdUsuario}";
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PutAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Error al actualizar el usuario";
            return View(usuario);
        }

        // ========== ELIMINAR USUARIO ==========
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            string url = $"{Url_API}/usuario/{id}";
            try
            {
                HttpResponseMessage response = await _httpClient.DeleteAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return BadRequest("Error al eliminar el usuario");
        }
    }
}
