const botoes = document.querySelectorAll("button");
const mensagem = document.getElementById("mensagem");

botoes.forEach(botao => {
  botao.addEventListener("click", () => {
    const dia = botao.getAttribute("data-dia");
    mensagem.innerText = "Hoje é " + dia + "!";
  });
});