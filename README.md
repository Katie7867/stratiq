<p align="center">
  <img src="https://github.com/Katie7867/stratiq/blob/main/Images/logo.png.png" width="220" alt="StratIQ Logo"/>
</p>

# StratIQ

StratIQ is an AI-powered **Insurance & Business Process Intelligence platform** designed to assist organisations in analysing operational challenges and evaluating insurance-related documents.

Built using **ASP.NET Core (MVC)** and integrated with the **OpenAI API**, StratIQ provides structured, consultant-style insights for both business problems and claims-based documents.

---

## 📖 Table of Contents

1. Introduction  
2. Purpose  
3. Objectives  
4. System Overview  
5. AI Integration  
6. Features  
7. Screens  
8. Tech Stack  
9. Functional Requirements  
10. Non-Functional Requirements  
11. Test Scenarios  
12. Security Considerations  
13. Repository  
14. AI Usage Disclosure  

---

## 🟢 Introduction

In modern insurance and BPO environments, organisations face increasing pressure to:

- Detect fraud  
- Maintain compliance  
- Improve operational efficiency  

StratIQ addresses these challenges by leveraging **AI-driven analysis** to provide structured insights similar to what a professional consultant would deliver.

The system allows users to:
- Enter business problems  
- Upload insurance-style documents  
- Receive structured analysis reports  

---

## 🟠 Purpose

The purpose of StratIQ is to:

- Simulate **consulting-level business analysis**
- Assist in **claims evaluation and fraud detection**
- Improve **decision-making through structured AI insights**

---

## 🎯 Objectives

- Build a functional AI-powered web application using ASP.NET MVC  
- Integrate OpenAI for intelligent analysis  
- Provide structured outputs (SWOT, risk, recommendations)  
- Simulate real-world **Insurance & BPO workflows**  
- Ensure usability, reliability, and clean UI design  

---

## ⚙️ System Overview

StratIQ follows a simple but effective architecture:

| Layer | Description |
|------|------------|
| Frontend | Razor Views + Bootstrap UI |
| Backend | ASP.NET Core MVC Controllers |
| AI Layer | OpenAI API (Responses API) |

### Flow:
1. User inputs a business problem OR uploads a document  
2. Backend processes and sends structured prompt to AI  
3. AI returns analysis  
4. System formats and displays results  

---

## 🤖 AI Integration

StratIQ integrates with the **OpenAI API** to generate structured consulting outputs.

### Key Details:

- Model: `gpt-4.1-mini`  
- Endpoint: `/v1/responses`  
- Prompt Engineering: Tailored for **Insurance BPO & Compliance**

### Example Capabilities:

- Business problem analysis  
- Fraud detection indicators  
- Compliance risk identification  
- Operational improvement suggestions  

---

## 🧩 Features

### Core Features

- AI Business Problem Analysis  
- Insurance Document Analysis  
- Structured Consulting Reports  
- Fraud & Risk Identification  
- Error Handling & Fallback System  

### Smart Capabilities

- Detects missing documentation  
- Flags policy violations  
- Identifies potential fraud patterns  
- Suggests process improvements  

---

## 📸 Screens

### 🔹 Business Analysis
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/analysis1.png" width="600"/>
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/analysis2.png" width="600"/>
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/analysis3.png" width="600"/>
<img src=" https://github.com/Katie7867/stratiq/blob/main/Images/analysis4.png" width="600"/>
<img src=" https://github.com/Katie7867/stratiq/blob/main/Images/analysis5.png " width="600"/> 

### 🔹 File Analysis
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/filetest1.png" width="600"/>
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/filetest2.png" width="600"/>
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/filetest3.png" width="600"/>
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/filetest4.png" width="600"/>
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/filetest5.png" width="600"/>

### 🔹 Error Handling
<img src="https://github.com/Katie7867/stratiq/blob/main/Images/errorhadnling.png" width="600"/>

---

## 🧰 Tech Stack

| Layer | Technology |
|------|-----------|
| Backend | ASP.NET Core MVC |
| Frontend | HTML, CSS, Bootstrap |
| Language | C# |
| API | OpenAI Responses API |
| Hosting | Local (Deployment Ready) |

---

## ⚡ Functional Requirements

- Input business problems  
- Upload `.txt` documents  
- Generate structured AI reports  
- Display formatted insights  
- Validate inputs and handle errors  

---

## 🛡 Non-Functional Requirements

- **Performance:** Fast response via lightweight model  
- **Security:** API keys excluded from repository  
- **Usability:** Clean and intuitive UI  
- **Reliability:** Fallback responses if API fails  

---

## 🧪 Test Scenarios

A dedicated **Samples folder** is included:

### 📄 Document Testing

- `sample-claim-high-risk.txt` → Fraud detection  
- `sample-claim-clean.txt` → Normal processing  

### 💬 Manual Input Testing

- Insurance delays & complaints  
- Fraud-related claim patterns  
- Retail conversion issues  

### ⚠ Edge Cases

- Empty input  
- Short input  
- Invalid file types  

---

## 🔐 Security Considerations

- API keys are **NOT stored in the repository**  
- Recommended setup:
  - Environment Variables  
  - User Secrets  

Example:

```bash
OPENAI_API_KEY=your_key_here
```

## 🧭 Repository

**GitHub Repository:**  
👉 https://github.com/Katie7867/stratiq


## 🤖 AI Usage Disclosure

AI was used responsibly during development for:

- Debugging and troubleshooting  
- Improving prompt engineering  
- Enhancing UI/UX structure  
- Learning best practices  

All implementation, design decisions, and logic were developed manually.
