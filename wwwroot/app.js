const API_URL = "/api";
let produtosCache = [];
const produtoModal = new bootstrap.Modal(document.getElementById("produtoModal"));
const usuarioPerfilModal = new bootstrap.Modal(document.getElementById("usuarioPerfilModal"));
// utilitários de sessão
function getSession() {
  const raw = localStorage.getItem("lanchonete_auth");
  return raw ? JSON.parse(raw) : null;
}

function setSession(data) {
  localStorage.setItem("lanchonete_auth", JSON.stringify(data));
}

function clearSession() {
  localStorage.removeItem("lanchonete_auth");
}

function isAdmin() {
  return getSession()?.perfil === "Admin";
}

// Exibir alertas Bootstrap
function showAlert(message, type = "success") {
  const container = document.getElementById("alertContainer");
  container.innerHTML = `
    <div class="alert alert-${type} alert-dismissible fade show shadow-sm" role="alert">
      ${message}
      <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>`;
}

// chamada a api com tratamento de erros e autenticação
async function apiFetch(endpoint, options = {}) {
  const session = getSession();
  const headers = {
    "Content-Type": "application/json",
    ...(options.headers || {})
  };

  if (session?.token) {
    headers["Authorization"] = `Bearer ${session.token}`;
  }

  const response = await fetch(`${API_URL}${endpoint}`, { ...options, headers });

  if (response.status === 401) {
    clearSession();
    renderScreen();
    throw new Error("Sessão expirada ou credenciais inválidas. Faça login novamente.");
  }

  if (response.status === 403) {
    throw new Error("Acesso negado: apenas usuários Admin podem realizar esta ação.");
  }

  if (response.status === 204) return null;

  const data = await response.json().catch(() => null);
  if (!response.ok) {
    const msg = data?.mensagem || data?.title || "Erro ao comunicar com a API.";
    throw new Error(msg);
  }

  return data;
}

// alterna entre tela de Login e tela principal
function renderScreen() {
  const session = getSession();
  const authSection = document.getElementById("authSection");
  const appSection = document.getElementById("appSection");
  const userInfoBar = document.getElementById("userInfoBar");
  const btnNovoProduto = document.getElementById("btnNovoProduto");

  if (!session) {
    authSection.classList.remove("d-none");
    appSection.classList.add("d-none");
    userInfoBar.classList.add("d-none");
    userInfoBar.classList.remove("d-flex");
    return;
  }

  authSection.classList.add("d-none");
  appSection.classList.remove("d-none");
  userInfoBar.classList.remove("d-none");
  userInfoBar.classList.add("d-flex");

  document.getElementById("userName").textContent = session.nome;
  document.getElementById("userRoleBadge").textContent = session.perfil;

  //aparece botão "Novo Produto" e coluna de ações apenas para quem for Admin
  btnNovoProduto.classList.toggle("d-none", !isAdmin());
  document.querySelectorAll(".col-acoes").forEach(el => {
    el.classList.toggle("d-none", !isAdmin());
  });

  carregarProdutos();
  const usuariosSection = document.getElementById("usuariosAdminSection");
  if (isAdmin()) {
    usuariosSection.classList.remove("d-none");
    carregarUsuarios();
  } else {
    usuariosSection.classList.add("d-none");
  }
}

// Login
document.getElementById("loginForm").addEventListener("submit", async (e) => {
  e.preventDefault();
  try {
    const data = await apiFetch("/Auth/login", {
      method: "POST",
      body: JSON.stringify({
        email: document.getElementById("loginEmail").value.trim(),
        senha: document.getElementById("loginSenha").value
      })
    });
    setSession(data);
    showAlert(`Bem-vindo(a), <strong>${data.nome}</strong>!`, "success");
    renderScreen();
  } catch (err) {
    showAlert(err.message, "danger");
  }
});

// cadastro do usuário
document.getElementById("registerForm").addEventListener("submit", async (e) => {
  e.preventDefault();

  const nome = document.getElementById("regNome").value.trim();
  const email = document.getElementById("regEmail").value.trim();
  const senha = document.getElementById("regSenha").value;
  const perfil = document.getElementById("regPerfil").value;

  try {
    await apiFetch("/Auth/registrar", {
      method: "POST",
      body: JSON.stringify({ nome, email, senha, perfil })
    });

    // limpa o formulário de cadastro
    e.target.reset();

    // volta automaticamente para a aba de login
    const loginTabBtn = document.querySelector('[data-bs-target="#loginTab"], [data-bs-target="#tabLogin"], #login-tab');
    if (loginTabBtn) {
      bootstrap.Tab.getOrCreateInstance(loginTabBtn).show();
    }

    // exibe a mensagem de sucesso sem autenticar automaticamente
    showAlert("Cadastro realizado com sucesso! Agora faça login com o e-mail e a senha cadastrados.", "success");
  } catch (err) {
    showAlert(err.message, "danger");
  }
});

// logout
document.getElementById("btnLogout").addEventListener("click", () => {
  clearSession();
  showAlert("Você saiu do sistema.", "info");
  renderScreen();
});

// listar produtos
async function carregarProdutos() {
  const tbody = document.getElementById("produtosTableBody");
  tbody.innerHTML = `<tr><td colspan="7" class="text-center py-4 text-muted">Carregando...</td></tr>`;

  try {
    produtosCache = await apiFetch("/Produtos");
    atualizarFiltroCategorias();
    renderTabelaProdutos();
  } catch (err) {
    tbody.innerHTML = `<tr><td colspan="7" class="text-center py-4 text-danger">${err.message}</td></tr>`;
  }
}

function atualizarFiltroCategorias() {
  const select = document.getElementById("filtroCategoria");
  const atual = select.value;
  const categorias = [...new Set(produtosCache.map(p => p.categoria))].sort();

  select.innerHTML = `<option value="">Todas as categorias</option>` +
    categorias.map(c => `<option value="${c}">${c}</option>`).join("");
  select.value = atual;
}

function renderTabelaProdutos() {
  const tbody = document.getElementById("produtosTableBody");
  const termo = document.getElementById("buscaInput").value.toLowerCase();
  const categoria = document.getElementById("filtroCategoria").value;
  const admin = isAdmin();

  const filtrados = produtosCache.filter(p => {
    const matchTexto = p.nome.toLowerCase().includes(termo) ||
      (p.descricao || "").toLowerCase().includes(termo);
    const matchCategoria = !categoria || p.categoria === categoria;
    return matchTexto && matchCategoria;
  });

  if (filtrados.length === 0) {
    tbody.innerHTML = `<tr><td colspan="7" class="text-center py-4 text-muted">Nenhum produto encontrado.</td></tr>`;
    return;
  }

  tbody.innerHTML = filtrados.map(p => `
    <tr>
      <td>${p.id}</td>
      <td>
        <div class="fw-semibold">${p.nome}</div>
        <small class="text-muted">${p.descricao || ""}</small>
      </td>
      <td><span class="badge bg-secondary">${p.categoria}</span></td>
      <td class="fw-semibold">R$ ${Number(p.preco).toFixed(2).replace(".", ",")}</td>
      <td>${p.estoque}</td>
      <td>
        ${p.ativo
      ? '<span class="badge bg-success">Ativo</span>'
      : '<span class="badge bg-danger">Inativo</span>'}
      </td>
      <td class="text-end ${admin ? "" : "d-none"}">
        <button class="btn btn-sm btn-outline-primary me-1" onclick="abrirModalEdicao(${p.id})">
          <i class="bi bi-pencil"></i>
        </button>
        <button class="btn btn-sm btn-outline-danger" onclick="excluirProduto(${p.id}, '${p.nome.replace(/'/g, "\\'")}')">
          <i class="bi bi-trash"></i>
        </button>
      </td>
    </tr>
  `).join("");
}

// abrir modal para novo produto
document.getElementById("btnNovoProduto").addEventListener("click", () => {
  document.getElementById("produtoModalTitle").textContent = "Novo Produto";
  document.getElementById("produtoForm").reset();
  document.getElementById("produtoId").value = "";
  document.getElementById("prodAtivo").checked = true;
  produtoModal.show();
});

// abrir modal pra editar produto
window.abrirModalEdicao = function (id) {
  const p = produtosCache.find(item => item.id === id);
  if (!p) return;

  document.getElementById("produtoModalTitle").textContent = `Editar Produto #${p.id}`;
  document.getElementById("produtoId").value = p.id;
  document.getElementById("prodNome").value = p.nome;
  document.getElementById("prodDescricao").value = p.descricao || "";
  document.getElementById("prodCategoria").value = p.categoria;
  document.getElementById("prodPreco").value = p.preco;
  document.getElementById("prodEstoque").value = p.estoque;
  document.getElementById("prodAtivo").checked = p.ativo;
  produtoModal.show();
};

// Salvando produto (POST ou PUT)
document.getElementById("produtoForm").addEventListener("submit", async (e) => {
  e.preventDefault();
  const id = document.getElementById("produtoId").value;

  const payload = {
    nome: document.getElementById("prodNome").value.trim(),
    descricao: document.getElementById("prodDescricao").value.trim(),
    categoria: document.getElementById("prodCategoria").value.trim(),
    preco: parseFloat(document.getElementById("prodPreco").value),
    estoque: parseInt(document.getElementById("prodEstoque").value, 10),
    ativo: document.getElementById("prodAtivo").checked
  };

  try {
    if (id) {
      await apiFetch(`/Produtos/${id}`, { method: "PUT", body: JSON.stringify(payload) });
      showAlert("Produto atualizado com sucesso!", "success");
    } else {
      await apiFetch("/Produtos", { method: "POST", body: JSON.stringify(payload) });
      showAlert("Produto cadastrado com sucesso!", "success");
    }
    produtoModal.hide();
    carregarProdutos();
  } catch (err) {
    showAlert(err.message, "danger");
  }
});

// excluindo o produto
window.excluirProduto = async function (id, nome) {
  if (!confirm(`Deseja realmente excluir o produto "${nome}"?`)) return;

  try {
    await apiFetch(`/Produtos/${id}`, { method: "DELETE" });
    showAlert(`Produto "${nome}" excluído.`, "warning");
    carregarProdutos();
  } catch (err) {
    showAlert(err.message, "danger");
  }
};

// eventos de busca 
document.getElementById("buscaInput").addEventListener("input", renderTabelaProdutos);
document.getElementById("filtroCategoria").addEventListener("change", renderTabelaProdutos);
document.getElementById("btnAtualizar").addEventListener("click", carregarProdutos);

// Listar usuários só admin 
async function carregarUsuarios() {
  const tbody = document.getElementById("usuariosTableBody");
  tbody.innerHTML = `<tr><td colspan="5" class="text-center py-4 text-muted">Carregando...</td></tr>`;

  try {
    const usuarios = await apiFetch("/Auth/usuarios");
    const emailLogado = getSession()?.email?.toLowerCase();

    if (usuarios.length === 0) {
      tbody.innerHTML = `<tr><td colspan="5" class="text-center py-4 text-muted">Nenhum usuário encontrado.</td></tr>`;
      return;
    }

    tbody.innerHTML = usuarios.map(u => {
      const ehProprioUsuario = u.email.toLowerCase() === emailLogado;
      return `
        <tr>
          <td>${u.id}</td>
          <td class="fw-semibold">${u.nome}</td>
          <td>${u.email}</td>
          <td>
            ${u.perfil === "Admin"
          ? '<span class="badge bg-warning text-dark">Admin</span>'
          : '<span class="badge bg-info text-dark">Atendente</span>'}
          </td>
          <td class="text-end">
            ${ehProprioUsuario
          ? '<span class="badge bg-secondary">Você</span>'
          : `<button class="btn btn-sm btn-outline-primary me-1" onclick="abrirModalPerfil(${u.id}, '${u.nome.replace(/'/g, "\\'")}', '${u.perfil}')">
                   <i class="bi bi-pencil"></i> Editar
                 </button>
                 <button class="btn btn-sm btn-outline-danger" onclick="excluirUsuario(${u.id}, '${u.nome.replace(/'/g, "\\'")}')">
                   <i class="bi bi-trash"></i> Excluir
                 </button>`}
          </td>
          </td>
        </tr>
      `;
    }).join("");
  } catch (err) {
    tbody.innerHTML = `<tr><td colspan="5" class="text-center py-4 text-danger">${err.message}</td></tr>`;
  }
}

// excluir usuário só admin e não ele mesmo
window.excluirUsuario = async function (id, nome) {
  if (!confirm(`Deseja realmente excluir o usuário "${nome}"?`)) return;

  try {
    await apiFetch(`/Auth/usuarios/${id}`, { method: "DELETE" });
    showAlert(`Usuário "${nome}" excluído com sucesso.`, "warning");
    carregarUsuarios();
  } catch (err) {
    showAlert(err.message, "danger");
  }
};
window.abrirModalPerfil = function (id, nome, perfilAtual) {
  document.getElementById("usuarioEditId").value = id;
  document.getElementById("usuarioEditNome").textContent = nome;
  document.getElementById("usuarioEditPerfil").value = perfilAtual;
  usuarioPerfilModal.show();
};

// salvar novo perfil (PUT)
document.getElementById("usuarioPerfilForm").addEventListener("submit", async (e) => {
  e.preventDefault();
  const id = document.getElementById("usuarioEditId").value;
  const perfil = document.getElementById("usuarioEditPerfil").value;

  try {
    await apiFetch(`/Auth/usuarios/${id}`, {
      method: "PUT",
      body: JSON.stringify({ perfil })
    });
    usuarioPerfilModal.hide();
    showAlert("Perfil do usuário atualizado com sucesso!", "success");
    carregarUsuarios();
  } catch (err) {
    showAlert(err.message, "danger");
  }
});

document.getElementById("btnAtualizarUsuarios").addEventListener("click", carregarUsuarios);

renderScreen();