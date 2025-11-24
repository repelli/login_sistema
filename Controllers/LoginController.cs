
using LOGIN_SISTEMA.Data;
using Microsoft.AspNetCore.Mvc;

namespace LOGIN_SISTEMA;
public class LoginController : Controller
    {
        private readonly AppDbContext _context;
        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        //action para direciornar para o login Index


        public IActionResult Index()
        {
            return View(); //retorna para dentro da pasta login
        }

        //valida de acordo com a actino

        [HttpPost] //quando envia dados para criar o login

        public IActionResult Entrar(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))//verifica se existe espeço em branco ou se esta vazio
            {
                ViewBag.Erro = "Preencha todos os campos."; //mensagem temporária que é carregada, como uma muchila
                return View("Index");

            }
            //hash da senha digitada
            byte[] senhaDigitadaHash = HashService.GerarHashBytes(senha);   //pega a senha digita e gera hash para comparar com bd
                                                                            // vai buscar o usuario pelo e-mail

            //firstOrDefault - procura o usuário pelo email, se não encotrar retona null
            var usuario = _context.Usuarios.FirstOrDefault(usuario => usuario.Email == email); // verifica se o e-mail é igual ao digitado buscando do bd
            if (usuario == null)
            {
                ViewBag.Erro = "E-mail ou senha incorretos.";
                return View("Index");
            }

            //comparar byte a byte da senha para verificar se esta correto
            // SequenciaEqual  - > retorna false se qualquer byte estiver diferente

            if (!usuario.SenhaHash.SequenceEqual(senhaDigitadaHash))
            {
                ViewBag.Erro = "E-mail ou senha incorretos.";
                return View("Index");
            }
            //Login estiver OK -> salva na sessão
            HttpContext.Session.SetString("UsuarioNome", usuario.NomeCompleto);
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);

            // se estivar tudo ok retorna para index da home, não da login
            return RedirectToAction("Index", "Home");


        }

        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index"); // limpa a sessão e retorna para a tela de login

        }


    }