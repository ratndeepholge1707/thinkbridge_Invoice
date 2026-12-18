document.addEventListener("DOMContentLoaded", function () {
    const container = document.getElementById("invoice-container");

    var apiBase = (window.INVOICE_API_BASE || "").replace(/\/$/, "");
    fetch(apiBase + "/api/invoice")
        .then(function (response) {
            if (!response.ok) {
                throw new Error("Request failed with status " + response.status);
            }
            return response.json();
        })
        .then(function (data) {
            const items = Array.isArray(data.items) ? data.items : [];
            const total = data.total != null
                ? Number(data.total)
                : items.reduce(function (sum, item) { return sum + Number(item.price); }, 0);

            const rows = items.map(function (item) {
                return "<tr><td>" + escapeHtml(item.name) + "</td><td class=\"num\">$" + formatMoney(item.price) + "</td></tr>";
            }).join("");

            container.innerHTML =
                "<div class=\"meta\">" +
                    "<div><span>Invoice</span><strong>#" + escapeHtml(data.invoiceId) + "</strong></div>" +
                    "<div><span>Customer</span><strong>" + escapeHtml(data.customerName) + "</strong></div>" +
                "</div>" +
                "<table>" +
                    "<thead><tr><th>Item</th><th class=\"num\">Price</th></tr></thead>" +
                    "<tbody>" + rows + "</tbody>" +
                    "<tfoot><tr><td>Total</td><td class=\"num\">$" + formatMoney(total) + "</td></tr></tfoot>" +
                "</table>";
        })
        .catch(function (error) {
            console.error("Failed to load invoice:", error);
            container.innerHTML = "<p class=\"error\">Failed to load invoice.</p>";
        });
});

function formatMoney(value) {
    return Number(value).toFixed(2);
}

function escapeHtml(value) {
    return String(value ?? "")
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;");
}
