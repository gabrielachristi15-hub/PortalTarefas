import { TarefasApiClient } from "../Generated/TarefasApiClient";

const api = new TarefasApiClient("http://localhost:5192", {
    fetch: (url, init) => globalThis.fetch(url, init)
});

async function main() {
    const resultado = await api.tarefasGET3(
        1,
        10,
        "id",
        "asc",
        undefined,
        undefined
    );

    console.log("Resposta da API:");
    console.log(JSON.stringify(resultado, null, 2));

    console.log("Total de registros:", resultado.totalRegistros);
}

main().catch((erro) => {
    console.error("Erro ao consultar a API:", erro);
    process.exitCode = 1;
});