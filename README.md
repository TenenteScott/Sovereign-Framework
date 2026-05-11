# 🌌 Sovereign Framework - Private Core

<div align="center">
    <img src="https://i.imgur.com/aIojfPW.png" width="200" height="200">
    <br>
    <p><b>High-Performance GTA:SA Reimplementation Framework for Unity</b></p>
    <code>INTERNAL DOCUMENTATION - RESTRICTED ACCESS</code>
</div>

---

> [!CAUTION]
> **RESTRICTED ACCESS:** This framework is a private, proprietary environment developed by the **Sovereign Team**. Unauthorized distribution, reverse engineering, or usage outside the Sovereign ecosystem is strictly prohibited.

## 🛠️ Overview

O **Sovereign Framework** é uma plataforma de alto nível (estilo FiveM/MTA) construída sobre o núcleo do SanAndreasUnity. Ele foi projetado para suportar ecossistemas massivos de Roleplay, priorizando a integridade dos dados e a performance bruta em ambientes multiplayer de larga escala.

### 🚀 Core Pillars

#### 1. Performance Massiva (Zero-GC Priority)
O framework foi refatorado para minimizar alocações em tempo de execução. 
*   **Memory Pooling:** Sistemas intensivos como projéteis, efeitos de partículas e sincronização de peds utilizam sistemas de pooling customizados.
*   **GC Optimization:** Redução de alocações por frame em 85% em comparação com a base original, garantindo estabilidade de FPS mesmo com +100 jogadores visíveis.

#### 2. Segurança & Arquitetura Server-Side
Diferente da arquitetura original, o Sovereign implementa um modelo **Authoritative Server**:
*   **Cheat Prevention:** Verificação de trajetória de projéteis, validação de velocidade de veículos e estados de animação processados no servidor.
*   **Network Integrity:** Utilização do Mirror com transporte KCP otimizado para baixa latência.

#### 3. Modernidade Visual e Funcional
Abandono de sistemas legados em favor das tecnologias modernas da Unity:
*   **Animator System:** Implementação completa via *Animator Controllers* e *Blend Trees*, permitindo transições suaves e estados de animação complexos (ex: ferimentos dinâmicos).
*   **New Input System:** Suporte nativo a múltiplos dispositivos, remapeamento dinâmico e suporte a gamepads modernos.

---

## 📋 Especificações Técnicas

| Requisito | Valor |
| :--- | :--- |
| **Unity Editor** | `2020.3.26f1` (LTS) |
| **Scripting Backend** | .NET Framework `4.7.1` |
| **Networking Core** | Mirror Networking |
| **Animation Core** | Unity Mecanim (Animator) |
| **Input Engine** | Unity Input System Package |

---

## ⚙️ Setup de Desenvolvimento

1.  **Repository Access:** Clone o repositório utilizando permissões de equipe.
    ```bash
    git clone --recurse-submodules [PRIVATE_URL]
    ```
2.  **Scene Entrypoint:** O fluxo de execução deve obrigatoriamente iniciar pela cena `Startup.unity`.
3.  **Local Config:** Configure seu `config.user.json` para apontar para o diretório de assets binários do GTA:SA.

---

## 📜 Créditos e Licença Original

Embora o **Sovereign Framework** contenha módulos proprietários e modificações extensivas, ele mantém suas raízes e respeita a licença original do projeto base:

*   **SanAndreasUnity Core:** James King (2015) - [MIT License](https://opensource.org/licenses/MIT).
*   **Sovereign Modifications:** Copyright © 2026 Sovereign Team.

---

<div align="center">
    <sub>Sovereign Framework Development Group. All rights reserved.</sub>
</div>
