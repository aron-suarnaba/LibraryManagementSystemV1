const today = new Date().toLocaleDateString('en-CA');

const formattedDate = new Intl.DateTimeFormat('en-US', {
    month: 'long',
    day: 'numeric',
    year: 'numeric'
}).format(new Date);

document.getElementById("createdPublishDate").value = today;
document.getElementsByClassName("formattedDate").textContent = formattedDate;