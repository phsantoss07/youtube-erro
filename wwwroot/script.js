document.getElementById('uploadForm').addEventListener('submit', function(event) {
    event.preventDefault();

    const mensagemDiv = document.getElementById('mensagem');
    mensagemDiv.style.display = 'none';

    const apiUrl = 'https://localhost:7267/api/Videos'; 
    
    const formData = new FormData();

    formData.append('Titulo', document.getElementById('titulo').value);
    formData.append('Canal', document.getElementById('canal').value);
    formData.append('DuracaoSegundos', document.getElementById('duracaoSegundos').value);
    
    const capaFile = document.getElementById('capa').files[0];
    const videoFile = document.getElementById('videoFile').files[0];

    if (capaFile) {
        formData.append('Imagem', capaFile);
    }
    if (videoFile) {
        formData.append('VideoArquivo', videoFile);
    }

    fetch(apiUrl, {
        method: 'POST',
        body: formData 
    })
    .then(async response => {
        if (response.ok) {
            exibirMensagem('Vídeo cadastrado com sucesso e salvo no servidor!', 'sucesso');
            document.getElementById('uploadForm').reset();
        } else {
            const errorText = await response.text();
            throw new Error(errorText || `Erro no servidor: Status ${response.status}`);
        }
    })
    .catch(error => {
        console.error('Erro na requisição:', error);
        exibirMensagem(`Falha ao cadastrar vídeo: ${error.message}`, 'erro');
    });
});

function exibirMensagem(texto, tipo) {
    const mensagemDiv = document.getElementById('mensagem');
    mensagemDiv.textContent = texto;
    mensagemDiv.className = '';
    mensagemDiv.classList.add(tipo); 
    mensagemDiv.style.display = 'block';
}