// Navigation functionality
document.querySelectorAll('.nav-item').forEach(item => {
    item.addEventListener('click', function (e) {
        e.preventDefault();

        // Remove active class from all items
        document.querySelectorAll('.nav-item').forEach(nav => {
            nav.classList.remove('active');
        });

        // Add active class to clicked item
        this.classList.add('active');
    });
});

// Quick action button functionality
document.querySelectorAll('.action-btn').forEach(btn => {
    btn.addEventListener('click', function () {
        // Add click effect
        this.style.transform = 'scale(0.95)';
        setTimeout(() => {
            this.style.transform = '';
        }, 150);

        // Show action feedback
        const action = this.textContent.trim();
        console.log(`${action} action triggered`);
    });
});

// Pagination functionality
document.querySelectorAll('.page-btn').forEach(btn => {
    btn.addEventListener('click', function () {
        if (!this.textContent.includes('Previous') && !this.textContent.includes('Next') && !this.textContent.includes('...')) {
            // Remove active class from all page buttons
            document.querySelectorAll('.page-btn').forEach(pageBtn => {
                pageBtn.classList.remove('active');
            });

            // Add active class to clicked button
            this.classList.add('active');
        }
    });
});

// Table row hover effects
document.querySelectorAll('tbody tr').forEach(row => {
    row.addEventListener('click', function () {
        const id = this.cells[0].textContent;
        console.log(`Selected request ID: ${id}`);
    });
});

// Admin info dropdown functionality
document.querySelector('.admin-info').addEventListener('click', function () {
    console.log('Admin dropdown clicked');
    // Here you would typically show a dropdown menu
});

// Responsive sidebar toggle (for mobile)
function toggleSidebar() {
    const sidebar = document.querySelector('.sidebar');
    sidebar.classList.toggle('collapsed');
}

// Auto-refresh functionality (optional)
setInterval(() => {
    // Update statistics or refresh data
    console.log('Auto-refresh triggered');
}, 30000); // Refresh every 30 seconds