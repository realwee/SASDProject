// เมื่อกดปุ่ม "ตอบกลับ" หรือ "แก้ไข" ให้โฟกัสที่ช่องพิมพ์ทันที
document.addEventListener('shown.bs.collapse', function (event) {
    const textarea = event.target.querySelector('textarea');
    if (textarea) {
        textarea.focus();
    }
});
