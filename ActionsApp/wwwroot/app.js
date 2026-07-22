async function calc() {

    const field1 = document.getElementById("field1").value;
    const field2 = document.getElementById("field2").value;
    const operation = document.getElementById("operation").value;
    const url = '/api/ActionsApp/calculate';

    validaions();
    try {

        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                ActionType: operation,
                FirstField: field1,
                SecondField: field2
            })
        });


        if (!response.ok) throw new Error("API returned error " + response.status);

        const data = await response.json();
        document.getElementById("result").value = data.result;

        const list = document.getElementById("lastActions");
        list.innerHTML = "";

        data.lastActions.forEach(a => {
            const li = document.createElement("li");
            const date = new Date(a.createdAt).toLocaleString();
           
            li.textContent = `Result: ${a.result }, Create Date:${date } `;
            list.appendChild(li);
        });
        const box = document.getElementById("actionCount");
        box.textContent = `Total Actions: ${data.countMonthActions}`;
    } catch (error) {
        document.getElementById("result").value = "Error: " + err.message;
    }
};

function validaions() {

    const field1 = document.getElementById("field1").value.trim();
    const field2 = document.getElementById("field2").value.trim();
    const operation = document.getElementById("operation").value;
    const resultBox = document.getElementById("result");

    if (!field1 || !field2) {
        resultBox.value = "Error: Both fields must be filled.";
        return;
    }

    // 2. Operation must be selected
    if (!operation) {
        resultBox.value = "Error: Please select an operation.";
        return;
    }

    // 3. Numeric operations must have valid numbers
    const numericOps = ["Add", "Subtract", "Multiply", "Divide"];
    if (numericOps.includes(operation)) {

        if (isNaN(field1) || isNaN(field2)) {
            resultBox.value = "Error: This operation requires numeric values.";
            return;
        }

        // 4. Divide by zero check
        if (operation === "Divide" && Number(field2) === 0) {
            resultBox.value = "Error: Cannot divide by zero.";
            return;
        }
    }

    // 5. String operations (example: ChainWords)
    if (operation === "ChainWords") {
        if (field1.length < 1 || field2.length < 1) {
            resultBox.value = "Error: Words cannot be empty.";
            return;
        }
    }
}

window.onload = async function () {
    const dropdown = document.getElementById("operation");

    try {
        const response = await fetch("/api/ActionsApp/actions");
        const actions = await response.json();

        dropdown.innerHTML = ""; // clear existing items
        const emptyOption = document.createElement("option");
        emptyOption.value = "";
        emptyOption.textContent = "-- Select Operation --";
        dropdown.appendChild(emptyOption);
        actions.forEach(action => {
            const option = document.createElement("option");
            option.value = action.value;
            option.textContent = action.text;
            dropdown.appendChild(option);
        });
    }
    catch (err) {
        console.error("Failed to load actions:", err);
    }
};