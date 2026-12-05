// Descarga archivos generados por la API (Excel/PDF) desde Blazor WebAssembly.
window.downloadFileFromBase64 = (fileName, contentType, base64) => {
    const link = document.createElement('a');
    link.download = fileName;
    link.href = `data:${contentType};base64,${base64}`;
    document.body.appendChild(link);
    link.click();
    link.remove();
};
