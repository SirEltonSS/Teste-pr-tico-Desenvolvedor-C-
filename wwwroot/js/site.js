"use strict";

document.addEventListener("DOMContentLoaded", () => {
    const buscarCepButton = document.getElementById("buscar-cep");
    if (!buscarCepButton) {
        return;
    }

    const cepInput = document.getElementById("Cep");
    const feedback = document.getElementById("cep-feedback");

    cepInput.addEventListener("input", () => {
        const digits = cepInput.value.replace(/\D/g, "").slice(0, 8);
        cepInput.value = digits.length > 5
            ? `${digits.slice(0, 5)}-${digits.slice(5)}`
            : digits;
    });

    buscarCepButton.addEventListener("click", async () => {
        const cep = cepInput.value.replace(/\D/g, "");
        feedback.textContent = "";
        feedback.className = "";

        if (cep.length !== 8) {
            feedback.textContent = "Informe um CEP válido com 8 dígitos.";
            feedback.className = "field-error";
            cepInput.focus();
            return;
        }

        buscarCepButton.disabled = true;
        buscarCepButton.setAttribute("aria-busy", "true");
        buscarCepButton.textContent = "Buscando...";

        try {
            const response = await fetch(`/Enderecos/BuscarCep?cep=${encodeURIComponent(cep)}`, {
                headers: { "Accept": "application/json" }
            });
            let data;

            try {
                data = await response.json();
            } catch {
                throw new Error("A consulta ao CEP retornou uma resposta inválida.");
            }

            if (!response.ok) {
                throw new Error(data.message || "Não foi possível consultar o CEP.");
            }

            cepInput.value = data.cep || cepInput.value;
            document.getElementById("Logradouro").value = data.logradouro || "";
            document.getElementById("Bairro").value = data.bairro || "";
            document.getElementById("Cidade").value = data.cidade || "";
            document.getElementById("Uf").value = data.uf || "";
            document.getElementById("Complemento").value = data.complemento || "";

            feedback.textContent = "CEP encontrado. Complete o número do endereço.";
            feedback.className = "field-success";
            document.getElementById("Numero").focus();
        } catch (error) {
            feedback.textContent = error.message;
            feedback.className = "field-error";
        } finally {
            buscarCepButton.disabled = false;
            buscarCepButton.removeAttribute("aria-busy");
            buscarCepButton.textContent = "Buscar CEP";
        }
    });
});
