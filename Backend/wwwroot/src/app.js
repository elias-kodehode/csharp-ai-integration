const form = document.querySelector("form");
const responseField = document.querySelector("#response-field");
const inputField = document.querySelector("#form-input");
const spinner = document.getElementById("spinner");

spinner.style.pointerEvents = "none";

toggleSpinner();

form.addEventListener("submit", async (e) => {
    const data = new FormData(form);
    inputField.value = "";
    setResponseText("");
    e.preventDefault();
    toggleSpinner();

    // var result = await sendPrompt(data.get("form-input"));
    await sendPromptStreamed(data.get("form-input"));
    // toggleSpinner();

    // setResponseText(result);
});



function setResponseText(text){
  responseField.textContent = text;
}


function toggleSpinner(){
  if(spinner.style.display === "none"){
    spinner.style.display = "block";
    return;
  }

  spinner.style.display = "none";
}

async function sendPrompt(prompt){
    const response = await fetch('https://localhost:5000/prompt', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      value: prompt
    })
  });

  return await response.json();
}



async function sendPromptStreamed(prompt){
    const response = await fetch("https://localhost:5000/prompt-stream", {
      method: "POST",
      headers: {
          "Content-Type": "application/json"
      },
      body: JSON.stringify({
          value: prompt
      })
  });

  const reader = response.body.getReader();
  const decoder = new TextDecoder();
  
  toggleSpinner();
  while (true) {
      const { done, value } = await reader.read();

      if (done) {
          break;
      }

      const chunk = decoder.decode(value, {
          stream: true
      });
      responseField.textContent += chunk;
  }

  console.log("stream finished");
}