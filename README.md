# Trilha .NET Desenvolvimento com Copilot

## 📋 Ideia da API

Esta API foi desenvolvida como projeto educacional para praticar desenvolvimento em **C# com ASP.NET Core** e validação de dados. O objetivo é fornecer um serviço robusto de **validação de cartões de crédito e débito**, implementando algoritmos reconhecidos pela indústria financeira.

A API permite validar cartões de forma isolada ou completa, identificando a bandeira (Visa, Mastercard, etc.) e garantindo que os dados fornecidos seguem os padrões de segurança estabelecidos.

---

## 🔍 Funcionalidades dos Métodos HTTP

### 1️⃣ **POST `/validacao/identificar-bandeira`**

**Objetivo:** Identificar a bandeira (marca) do cartão baseado no seu número.

**Entrada:**
```json
{
  "numero": "4532123456789012"
}
```

**Saída:**
```json
{
  "numero": "4532123456789012",
  "bandeira": "Visa"
}
```

**Bandeiras Suportadas:**
- Visa, Mastercard, American Express, Diners Club
- Discover, JCB, Elo, Hipercard, Aura, Voyager, EnRoute

---

### 2️⃣ **POST `/validacao/validar-numero`**

**Objetivo:** Validar o número do cartão utilizando o **Algoritmo de Luhn** (checksum padrão da indústria financeira).

**Entrada:**
```json
{
  "numero": "4532123456789012"
}
```

**Saída:**
```json
{
  "numero": "4532123456789012",
  "valido": true,
  "mensagem": "Número do cartão é válido."
}
```

**O que valida:**
- Verifica se contém apenas dígitos
- Aplica o algoritmo de Luhn para garantir checksum correto
- Retorna se o número é válido ou não

---

### 3️⃣ **POST `/validacao/validar-cvv`**

**Objetivo:** Validar o CVV (Código de Verificação do Cartão) também conhecido como código de segurança.

**Entrada:**
```json
{
  "cvv": "123"
}
```

**Saída:**
```json
{
  "cvv": "123",
  "valido": true,
  "mensagem": "CVV é válido."
}
```

**Validações:**
- Verifica se o CVV contém apenas dígitos
- Confirma se tem exatamente **3 ou 4 dígitos**
  - 3 dígitos: Visa, Mastercard, Discover, JCB
  - 4 dígitos: American Express

---

### 4️⃣ **POST `/validacao/validar-completo`**

**Objetivo:** Validação **completa e integrada** do cartão — número + CVV + identificação da bandeira em uma única requisição.

**Entrada:**
```json
{
  "numero": "4532123456789012",
  "cvv": "123"
}
```

**Saída:**
```json
{
  "numero": "4532123456789012",
  "numeroValido": true,
  "cvv": "123",
  "cvvValido": true,
  "bandeira": "Visa",
  "cartaoValido": true
}
```

**O que retorna:**
- Validação individual do número e CVV
- Identificação da bandeira
- Flag final `cartaoValido` indicando se **todos os critérios foram atendidos**

---

## 🛠️ Tecnologias Utilizadas

- **ASP.NET Core** - Framework web
- **C#** - Linguagem de programação
- **Swagger/OpenAPI** - Documentação interativa da API

---

## 📌 Notas de Segurança

⚠️ **Esta é uma API educacional.** Para ambientes de produção:
- Nunca armazene cartões completos em logs
- Use serviços de tokenização PCI-DSS compliant
- Implemente HTTPS obrigatoriamente
- Adicione autenticação e autorização