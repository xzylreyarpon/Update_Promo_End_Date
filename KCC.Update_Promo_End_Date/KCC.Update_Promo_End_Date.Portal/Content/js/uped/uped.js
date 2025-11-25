(function () {
    const toastEl = new bootstrap.Toast(document.getElementById('notificationToast'));
    const toastBody = document.getElementById('toastMessage');
    const promoContainer = document.getElementById('promoDetailsContainer');
    const bsCollapse = new bootstrap.Collapse(promoContainer, { toggle: false });
    let lastUpedCount = 0;
    let upedInterval = null;

    function showNotification(message, title = 'Notification', onCloseCallback = null) {
        document.getElementById('notificationModalLabel').innerText = title;
        document.getElementById('notificationModalBody').innerText = message;

        const modalEl = document.getElementById('notificationModal');
        const modal = bootstrap.Modal.getOrCreateInstance(modalEl);

        if (onCloseCallback) {
            modalEl.addEventListener('hidden.bs.modal', function handler() {
                modalEl.removeEventListener('hidden.bs.modal', handler);
                onCloseCallback();
            });
        }

        modal.show();

        setTimeout(() => {
            modal.hide();
        }, 1500);
    }

    function showNotifications(message, title = 'Notification', iconClass = 'fas fa-circle-success', onCloseCallback = null) {
        document.getElementById('notificationModalLabel').innerText = title;
        document.getElementById('notificationModalBody').innerText = message;

        const iconEl = document.getElementById('notificationIcon');
        if (iconClass) {
            iconEl.className = `${iconClass} fa-2x text-primary mb-3`; // Fixed string interpolation
            iconEl.classList.remove('d-none');
        } else {
            iconEl.classList.add('d-none');
        }

        const modalEl = document.getElementById('notificationModal');
        const modal = bootstrap.Modal.getOrCreateInstance(modalEl);

        if (onCloseCallback) {
            modalEl.addEventListener('hidden.bs.modal', function handler() {
                modalEl.removeEventListener('hidden.bs.modal', handler);
                onCloseCallback();
            });
        }

        modal.show();
    }

    loadUpedNotifications();

    function showPromoModal(promoId, displayId) {
        fetch('/UPED/GetPromoById', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ promoId, displayId })
        })
            .then(res => res.text())
            .then(html => {
                const modalBody = document.getElementById('promoModalBody');
                modalBody.innerHTML = html;

                const modal = new bootstrap.Modal(document.getElementById('promoDetailsModal'));
                modal.show();

                // ✅ Call pagination after content is rendered
                paginateRenderedPromos();
            })
            .catch(err => {
                showNotification(`Failed to load promo details: ${err.message}`, 'Error');
                console.error(err);
            });
    }

    //function countToBadge($badge, targetCount) {
    //    let current = 0;
    //    const displayCount = targetCount >= 100 ? 99 : targetCount;
    //    const interval = setInterval(() => {
    //        if (current >= displayCount) {
    //            $badge.textContent = targetCount >= 100 ? '99+' : displayCount.toString();
    //            clearInterval(interval);
    //        } else {
    //            current++;
    //            $badge.textContent = current.toString();
    //        }
    //    }, 15); // <-- This runs every 15ms up to 99 times
    //}

    function countToBadge($el, target) {
        const current = parseInt($el.textContent, 10) || 0;
        const maxSteps = 10;
        const step = Math.max(1, Math.floor(Math.abs(target - current) / maxSteps));
        let value = current;

        const update = () => {
            if (value === target) return;
            value += (value < target ? step : -step);
            if ((value < target && value + step > target) || (value > target && value - step < target)) {
                value = target;
            }
            $el.textContent = value >= 100 ? '99+' : value;
            requestAnimationFrame(update);
        };

        update();
    }


    function updateBadgeSmoothly($badge, targetCount) {
        const currentDisplay = $badge.textContent === '99+' ? 99 : parseInt($badge.textContent, 10) || 0;
        const displayCount = targetCount >= 100 ? 99 : targetCount;

        if (currentDisplay === displayCount) return;

        let current = currentDisplay;
        const step = current < displayCount ? 1 : -1;

        const interval = setInterval(() => {
            current += step;
            $badge.textContent = current >= 100 ? '99+' : current.toString();

            if (current === displayCount || current >= 99 || current <= 0) {
                clearInterval(interval);
                if (targetCount >= 100) $badge.textContent = '99+';
            }
        }, 15);
    }



    function loadUpedNotifications() {
        return fetch('/UPED/Ping', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
        })
            .then((res) => res.json())
            .then((res) => {
                const $list = document.getElementById('lstUped');
                const $badge = document.getElementById('lblUpedCnt');
                $list.innerHTML = '';
                $list.style.overflow = 'hidden';
                $list.style.maxHeight = 'none';

                // 🔄 Use the function here
                countToBadge($badge, res.totalCount ?? 0);

                if (res.status === 1 && res.recentItems && res.recentItems.length > 0) {
                    const maxItems = 4;
                    const limitedItems = res.recentItems.slice(0, maxItems);

                    limitedItems.forEach((item) => {
                        const ticket = item.TICKET_NO || 'N/A';
                        const promoId = item.PROMO_ID || 'N/A';
                        const displayId = item.PROMO_DISPLAY_ID || 'N/A';
                        const processedDate = item.PROCESSED_DATE ? new Date(item.PROCESSED_DATE).toLocaleString() : '';
                        const processedBy = item.PROCESSED_BY || 'Unknown';
                        const prevEnd = item.PREV_END_DATE || '-';
                        const newEnd = item.NEW_END_DATE || '-';
                    
                        const link = `
                            <a class="dropdown-item small text-wrap view-uped-item d-flex justify-content-between align-items-start" 
                                href="#" 
                                data-promo-id="${promoId}" 
                                data-display-id="${displayId}" 
                                style="color: #000000;">
                                
                                <div style="flex: 1;">
                                    <strong>${displayId !== 'N/A' ? `[${displayId}]` : `[${promoId}]`}</strong><br>
                                    <span><strong>Ticket:</strong> ${ticket}</span><br>
                                    <span><strong>By:</strong> ${processedBy}</span><br>
                                    <span><strong>From:</strong> ${prevEnd} ➜ <strong><br>
                                    To:</strong> ${newEnd}</span><br>
                                    <small>${processedDate}</small>
                                </div>
                                <div style="padding-left: 8px; padding-top: 35px;">
                                    <i class="fa fa-eye text-dark"></i>
                                </div>
                            </a>
                        `;
                        $list.insertAdjacentHTML('beforeend', link);
                    });


                    const showAllButton = `
                    <div class="dropdown-divider"></div>
                    <a class="dropdown-item text-center font-weight-bold text-primary" href="#" id="showAllUped" style="color: #000000;">Show all data</a>
                `;
                    $list.insertAdjacentHTML('beforeend', showAllButton);

                    // Attach click listeners
                    $list.querySelectorAll('.view-uped-item').forEach(item => {
                        item.addEventListener('click', (e) => {
                            e.preventDefault();
                            const promoId = item.getAttribute('data-promo-id');
                            const displayId = item.getAttribute('data-display-id');
                            showPromoDetailsInContainer(promoId, displayId);
                        });
                    });
                } else {
                    $list.innerHTML = '<span class="dropdown-item text-muted" style="color: #000000;">No recent UPED items</span>';
                }

                return res.totalCount ?? 0; // ✅ return current count
            })
            .catch((err) => {
                const $list = document.getElementById('lstUped');
                const $badge = document.getElementById('lblUpedCnt');
                $list.innerHTML = '<span class="dropdown-item text-danger" style="color: #000000;">Server error</span>';
                $badge.textContent = '0';
                console.error('loadUpedNotifications Error:', err);

                return 0; // 🛑 return fallback count
            });
    }

    function highlightBadgeTemporarily(element, duration = 5000) {
        if (!element) return;
        element.classList.add('bg-warning', 'text-dark'); // Add temporary style
        setTimeout(() => {
            element.classList.remove('bg-warning', 'text-dark'); // Revert
        }, duration);
    }

    document.addEventListener('DOMContentLoaded', function () {
        ToggleLoading('show');
        const table = document.getElementById('upedAuditTable');
        if (table) {
            const rows = table.getElementsByTagName('tbody')[0].getElementsByTagName('tr');
            for (let i = 7; i < rows.length; i++) {
                rows[i].style.display = 'none';
            }
        } else {
            console.warn('Table (upedAuditTable) not found');
        }

        const ticketInput = document.getElementById('ticketNo');
        const errorMessage = document.getElementById('errorMessage');
        if (ticketInput && errorMessage) {
            ticketInput.addEventListener('keypress', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    if (!ticketInput.value.trim()) {
                        errorMessage.textContent = 'Please enter a ticket number';
                        errorMessage.style.display = 'block';
                    } else {
                        errorMessage.style.display = 'none';
                    }
                }
            });
            ticketInput.addEventListener('input', function () {
                errorMessage.style.display = 'none';
                ticketInput.style.borderColor = ''; // Reset border color
                document.getElementById('ticketValidationResult').textContent = ''; // Clear validation message
            });
        } else {
            console.warn('ticketNo input or errorMessage element not found');
        }

        if (!upedInterval) {
            loadUpedNotifications()
                .then((initialCount) => {
                    lastUpedCount = initialCount;
                    upedInterval = setInterval(() => {
                        loadUpedNotifications()
                            .then((newCount) => {
                                if (newCount > lastUpedCount) {
                                    const badge = document.getElementById('lblUpedCnt');
                                    if (badge) {
                                        const current = parseInt(badge.textContent.replace('+', '')) || 0;
                                        countToBadge(badge, current, newCount);
                                        highlightBadgeTemporarily(badge, 5000);
                                    }
                                    lastUpedCount = newCount;
                                }
                            })
                            .catch((err) => {
                                console.error('[Polling Error]', err);
                            });
                    }, 10000);

                    // ✅ hide the loader AFTER everything is ready
                    ToggleLoading('hide');
                })
                .catch((err) => {
                    console.error('Initial load error:', err);
                    ToggleLoading('hide');
                });
        }

        // Inside document.addEventListener('DOMContentLoaded', ...)
        document.getElementById('validateTicketBtn') ?.addEventListener('click', function () {
            const ticketInput = document.getElementById('ticketNo');
            const ticketValidationResult = document.getElementById('ticketValidationResult');
            const updateButton = document.getElementById('updateButton'); // Reference to update button

            const ticketNo = ticketInput.value.trim();

            if (!ticketNo) {
                ticketValidationResult.textContent = 'Please enter a ticket number';
                ticketValidationResult.classList.remove('text-success');
                ticketValidationResult.classList.add('text-danger');
                ticketInput.style.borderColor = 'red'; // Red border for empty input
                updateButton.disabled = true; // Disable update button if invalid
                return;
            }

            // Enforce ticket number format (numeric, 4-10 digits, adjust as needed)
            if (!/^\d{4,10}$/.test(ticketNo)) {
                ticketValidationResult.textContent = 'Invalid ticket number format (use 4-10 digits)';
                ticketValidationResult.classList.remove('text-success');
                ticketValidationResult.classList.add('text-danger');
                ticketInput.style.borderColor = 'red'; // Red border for invalid format
                updateButton.disabled = true;
                return;
            }

            ToggleLoading('show'); // Show loading indicator

            fetch(`/UPED/ValidateTicket?ticketNo=${encodeURIComponent(ticketNo)}`, {
                method: 'GET',
                headers: { 'Accept': 'application/json' }
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error(`HTTP error! Status: ${response.status}`);
                    }
                    return response.json();
                })
                .then(data => {
                    ToggleLoading('hide');
                    if (data.valid) {
                        ticketValidationResult.textContent = `✔ ${data.message || 'Ticket is valid'}`;
                        ticketValidationResult.classList.remove('text-danger');
                        ticketValidationResult.classList.add('text-success');
                        ticketInput.style.borderColor = 'green'; // Green border for active ticket
                        updateButton.disabled = false;
                    } else {
                        ticketValidationResult.textContent = `✖ ${data.message || 'Ticket is invalid'}`;
                        ticketValidationResult.classList.remove('text-success');
                        ticketValidationResult.classList.add('text-danger');
                        ticketInput.style.borderColor = 'red'; // Red border for inactive ticket
                        updateButton.disabled = true;
                    }
                })
                .catch(err => {
                    ToggleLoading('hide');
                    ticketValidationResult.textContent = '✖ Error validating ticket';
                    ticketValidationResult.classList.remove('text-success');
                    ticketValidationResult.classList.add('text-danger');
                    ticketInput.style.borderColor = 'red'; // Red border for error
                    updateButton.disabled = true;
                    console.error('Ticket validation error:', err);
                    showNotification(`Error validating ticket: ${err.message}`, 'Error');
                });
        });
    });

    document.addEventListener('change', function (e) {
        if (e.target.id === 'selectAllCheckbox') {
            const allCheckboxes = document.querySelectorAll('.promo-checkbox');
            allCheckboxes.forEach(cb => cb.checked = e.target.checked);
        }
    });

    //document.addEventListener('click', (e) => {
    //    if (e.target && e.target.id === 'showAllUped') {
    //        e.preventDefault();

    //        const modal = new bootstrap.Modal(document.getElementById('showAllUpedModal'));
    //        modal.show();

    //        const tbody = document.querySelector('#upedAuditTable tbody');
    //        tbody.innerHTML = '<tr><td colspan="6" class="text-center text-muted">Loading...</td></tr>';

    //        fetch('/UPED/GetUPED', {
    //            method: 'POST',
    //            headers: {
    //                'Content-Type': 'application/json'
    //            }
    //        })
    //        .then((response) => response.json())
    //        .then((data) => {
    //            tbody.innerHTML = '';
            
    //            if (!data.recentItems || data.recentItems.length === 0) {
    //                tbody.innerHTML = '<tr><td colspan="6" class="text-center text-muted">No records found.</td></tr>';
    //                return;
    //            }
            
    //            data.recentItems.forEach(item => {
    //                const row = document.createElement('tr');
    //                row.innerHTML = `
    //                    <td>${item.PROMO_DISPLAY_ID || '-'}</td>
    //                    <td>${item.PROMO_ID || '-'}</td>
    //                    <td>${item.PREV_END_DATE || '-'}</td>
    //                    <td>${item.NEW_END_DATE || '-'}</td>
    //                    <td>${item.PROCESSED_BY || '-'}</td>
    //                    <td>${new Date(item.PROCESSED_DATE).toLocaleString()}</td>
    //                `;
    //                tbody.appendChild(row);
    //            });
    //        })
    //            .catch((err) => {
    //                console.error('Fetch error:', err);
    //                tbody.innerHTML = '<tr><td colspan="6" class="text-center text-danger">Failed to load data. Check console for details.</td></tr>';
    //                showNotification(`Error loading data: ${err.message}`, 'Error');
    //            });
    //    }
    //});

    document.addEventListener('click', (e) => {
        if (e.target.id === 'validateTicketBtn') {
            const ticketInput = document.getElementById('ticketNo');
            const ticketValidationResult = document.getElementById('ticketValidationResult');
            const updateButton = document.getElementById('updateButton');

            if (!ticketInput || !ticketValidationResult || !updateButton) {
                console.error('Missing elements:', {
                    ticketInput: !!ticketInput,
                    ticketValidationResult: !!ticketValidationResult,
                    updateButton: !!updateButton
                });
                showNotification('UI elements missing. Check console for details.', 'Error');
                return;
            }

            const ticketNo = ticketInput.value.trim();

            if (!ticketNo) {
                ticketValidationResult.textContent = 'Please enter a ticket number';
                ticketValidationResult.classList.remove('text-success');
                ticketValidationResult.classList.add('text-danger');
                updateButton.disabled = true;
                return;
            }

            if (!/^\d{4,10}$/.test(ticketNo)) {
                ticketValidationResult.textContent = 'Invalid ticket number format (use 4-10 digits)';
                ticketValidationResult.classList.remove('text-success');
                ticketValidationResult.classList.add('text-danger');
                updateButton.disabled = true;
                return;
            }

            ToggleLoading('show');

            fetch(`/UPED/ValidateTicket?ticketNo=${encodeURIComponent(ticketNo)}`, {
                method: 'GET',
                headers: { 'Accept': 'application/json' }
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error(`HTTP error! Status: ${response.status}`);
                    }
                    return response.json();
                })
                .then(data => {
                    ToggleLoading('hide');
                    if (data.valid) {
                        ticketValidationResult.textContent = `✔ ${data.message || 'Ticket is valid'}`;
                        ticketValidationResult.classList.remove('text-danger');
                        ticketValidationResult.classList.add('text-success');
                        updateButton.disabled = false;
                    } else {
                        ticketValidationResult.textContent = `✖ ${data.message || 'Ticket is invalid'}`;
                        ticketValidationResult.classList.remove('text-success');
                        ticketValidationResult.classList.add('text-danger');
                        updateButton.disabled = true;
                    }
                })
                .catch(err => {
                    ToggleLoading('hide');
                    ticketValidationResult.textContent = '✖ Error validating ticket';
                    ticketValidationResult.classList.remove('text-success');
                    ticketValidationResult.classList.add('text-danger');
                    updateButton.disabled = true;
                    console.error('Ticket validation error:', err);
                    showNotification(`Error validating ticket: ${err.message}`, 'Error');
                });
        }

        if (e.target && e.target.id === 'showAllUped') {
            e.preventDefault();

            const modal = new bootstrap.Modal(document.getElementById('showAllUpedModal'));
            modal.show();

            const tbody = document.querySelector('#upedAuditTable tbody');
            const paginationContainerId = 'upedPaginationContainer';

            tbody.innerHTML = '<tr><td colspan="6" class="text-center text-muted">Loading...</td></tr>';

            fetch('/UPED/GetUPED', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                }
            })
                .then((response) => response.json())
                .then((data) => {
                    const container = document.querySelector('#upedAuditTable').parentElement;
                    let pagination = document.getElementById(paginationContainerId);
                    if (pagination) pagination.remove(); // clear old

                    tbody.innerHTML = '';

                    if (!data.recentItems || data.recentItems.length === 0) {
                        tbody.innerHTML = '<tr><td colspan="6" class="text-center text-muted">No records found.</td></tr>';
                        return;
                    }

                    const pageSize = 10;
                    let currentPage = 1;
                    const totalPages = Math.ceil(data.recentItems.length / pageSize);

                    function renderPage(page) {
                        tbody.innerHTML = '';
                        const start = (page - 1) * pageSize;
                        const end = start + pageSize;
                        const itemsToShow = data.recentItems.slice(start, end);

                        itemsToShow.forEach(item => {
                            const row = document.createElement('tr');
                            row.innerHTML = `
                        <td>${item.PROMO_DISPLAY_ID || '-'}</td>
                        <td>${item.PROMO_ID || '-'}</td>
                        <td>${item.PREV_END_DATE || '-'}</td>
                        <td>${item.NEW_END_DATE || '-'}</td>
                        <td>${item.PROCESSED_BY || '-'}</td>
                        <td>${new Date(item.PROCESSED_DATE).toLocaleString()}</td>
                    `;
                            tbody.appendChild(row);
                        });

                        renderPaginationControls(page);
                    }

                    function renderPaginationControls(page) {
                        let paginationWrapper = document.getElementById(paginationContainerId);
                        if (paginationWrapper) paginationWrapper.remove();
                    
                        paginationWrapper = document.createElement('div');
                        paginationWrapper.id = paginationContainerId;
                        paginationWrapper.className = 'd-flex justify-content-end mt-3 pe-3';
                    
                        let html = `<nav><ul class="pagination pagination-sm mb-0">`;
                    
                        // Previous button
                        html += `<li class="page-item ${page === 1 ? 'disabled' : ''}">
                            <a class="page-link" href="#" data-page="${page - 1}">Previous</a>
                         </li>`;
                    
                        const visiblePages = [];
                        visiblePages.push(1);

                        if (currentPage > 2) {
                            visiblePages.push('...');
                        }

                        if (currentPage > 1 && currentPage < totalPages) {
                            visiblePages.push(currentPage);
                        }

                        if (currentPage < totalPages - 1) {
                            visiblePages.push('...');
                        }

                        if (totalPages > 1) {
                            visiblePages.push(totalPages);
                        }
                    
                        visiblePages.forEach(p => {
                            if (p === '...') {
                                html += `<li class="page-item disabled"><span class="page-link">…</span></li>`;
                            } else {
                                html += `<li class="page-item ${p === page ? 'active' : ''}">
                                    <a class="page-link" href="#" data-page="${p}">${p}</a>
                                 </li>`;
                            }
                        });
                    
                        // Next button
                        html += `<li class="page-item ${page === totalPages ? 'disabled' : ''}">
                            <a class="page-link" href="#" data-page="${page + 1}">Next</a>
                         </li>`;
                    
                        html += `</ul></nav>`;
                    
                        paginationWrapper.innerHTML = html;
                        container.appendChild(paginationWrapper);
                    
                        paginationWrapper.querySelectorAll('a.page-link').forEach(link => {
                            link.addEventListener('click', function (e) {
                                e.preventDefault();
                                const page = parseInt(this.dataset.page);
                                if (!isNaN(page) && page >= 1 && page <= totalPages) {
                                    currentPage = page;
                                    renderPage(page);
                                }
                            });
                        });
                    }


                    renderPage(currentPage);
                })
                .catch((err) => {
                    console.error('Fetch error:', err);
                    tbody.innerHTML = '<tr><td colspan="6" class="text-center text-danger">Failed to load data. Check console for details.</td></tr>';
                    showNotification(`Error loading data: ${err.message}`, 'Error');
                });
        }
    });

    document.getElementById('searchButton').addEventListener('click', () => {
        const searchErrorMessage = document.getElementById('searchErrorMessage');
        const rawInput = document.getElementById('promoDisplayIdSearch').value.trim();
        if (!rawInput) {
            bsCollapse.hide();
            showNotification('Please enter one or more Promo Display IDs', 'Notification', () => {
                const searchInput = document.getElementById('promoDisplayIdSearch');
                searchInput.value = '';
                searchInput.focus();
            });
            return;
        }

        const ids = rawInput.split(/[\s,;\/]+/).map((id) => id.trim()).filter((id) => id && !isNaN(id));

        if (ids.length === 0) {
            bsCollapse.hide();
            showNotification('Invalid Promo Display ID(s)', 'Notification', () => {
                const searchInput = document.getElementById('promoDisplayIdSearch');
                searchInput.value = '';
                searchInput.focus();
            });
            return;
        }

        ToggleLoading('show');

        fetch('/UPED/RenderPromoCards', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(ids),
        })
            .then(res => res.text())
            .then(html => {
                const promoContainer = document.getElementById('promoDetailsContainer');
                promoContainer.innerHTML = html;

                bootstrap.Collapse.getOrCreateInstance(promoContainer).show();

                document.querySelectorAll('.new-end-date').forEach(input => {
                    const currentEndDateStr = input.value;
                    const currentEndDate = new Date(currentEndDateStr);

                    // +1 day from current end date
                    const nextDay = new Date(currentEndDate);
                    nextDay.setDate(currentEndDate.getDate() + 1);

                    // Format next day as yyyy-mm-dd for initial value
                    const formattedNextDay = nextDay.toISOString().split('T')[0];
                    input.value = formattedNextDay;

                    flatpickr(input, {
                        dateFormat: 'Y-m-d',
                        minDate: nextDay,
                        defaultDate: nextDay
                    });
                });

                ToggleLoading('hide');

                const searchInput = document.getElementById('promoDisplayIdSearch');
                searchInput.value = '';
                searchInput.focus();
            })
            .catch(err => {
                ToggleLoading('hide');
                bsCollapse.hide();
                showNotification(`Error: ${err.message}`, 'Error');
            });
    });

    function paginateRenderedPromos(pageSize = 5) {
        const cards = document.querySelectorAll('#promoModalBody .promo-card'); // changed to modal
        const paginationWrapperId = 'renderedPromoPagination';
        let paginationWrapper = document.getElementById(paginationWrapperId);

        if (paginationWrapper) {
            paginationWrapper.remove();
        }

        if (cards.length <= pageSize) return;

        const totalPages = Math.ceil(cards.length / pageSize);
        let currentPage = 1;

        paginationWrapper = document.createElement('div');
        paginationWrapper.id = paginationWrapperId;
        paginationWrapper.className = 'd-flex justify-content-center mt-3';
        paginationWrapper.innerHTML = `
        <nav>
            <ul class="pagination pagination-sm mb-0"></ul>
        </nav>
    `;
        document.getElementById('promoModalBody').appendChild(paginationWrapper); // append to modal

        const paginationList = paginationWrapper.querySelector('ul');

        function showPage(page) {
            currentPage = page;
            cards.forEach((card, idx) => {
                card.style.display = (idx >= (page - 1) * pageSize && idx < page * pageSize) ? 'block' : 'none';
            });

            paginationList.innerHTML = '';
            for (let i = 1; i <= totalPages; i++) {
                const li = document.createElement('li');
                li.className = `page-item ${i === currentPage ? 'active' : ''}`;
                li.innerHTML = `<a class="page-link" href="#">${i}</a>`;
                li.addEventListener('click', (e) => {
                    e.preventDefault();
                    showPage(i);
                });
                paginationList.appendChild(li);
            }
        }

        showPage(1);
    }


    function formatOracleEndDate(inputDate) {
        const months = ['JAN', 'FEB', 'MAR', 'APR', 'MAY', 'JUN', 'JUL', 'AUG', 'SEP', 'OCT', 'NOV', 'DEC'];
        const dateObj = new Date(inputDate);
        const day = String(dateObj.getDate()).padStart(2, '0');
        const month = months[dateObj.getMonth()];
        const year = dateObj.getFullYear().toString().slice(-2);
        return `${day}-${month}-${year} 23:59:59`;
    }


    document.getElementById('promoDetailsContainer').addEventListener('click', (e) => {
        if (e.target.id === 'updateButton') {
            const ticketNo = document.getElementById('ticketNo').value.trim();
            if (!ticketNo) {
                showNotification('Please enter a ticket number');
                return;
            }

            const updates = [];
            const cards = document.querySelectorAll('.card');

            // Safely get current user from Razor view
            const currentUser = document.getElementById('currentUser') ?.value || '';

            cards.forEach((card) => {
                const checkbox = card.querySelector('.promo-checkbox');
                const dateInput = card.querySelector('.new-end-date');
                if (checkbox.checked) {
                    const newDate = dateInput.value;
                    const promoDisplayId = dateInput.getAttribute('data-promo-id');
                    const promoId = dateInput.getAttribute('data-promo-id-value');
                    if (newDate && promoDisplayId) {
                        // Validate date
                        if (isNaN(new Date(newDate))) {
                            showNotification(`Invalid date for Promo ${promoDisplayId}`);
                            return;
                        }
                        updates.push({
                            PromoDisplayId: String(promoDisplayId), // Explicit string
                            PromoId: promoId !== 'N/A' ? String(promoId) : '',
                            NewEndDate: formatOracleEndDate(newDate),
                            TicketNo: ticketNo,
                            ProcessedBy: currentUser
                        });
                    }
                }
            });

            if (updates.length === 0) {
                showNotification('No promos selected or no valid dates provided');
                return;
            }

            console.log(`Updates to send:`, JSON.stringify(updates, null, 2));

            ToggleLoading('show');

            const endpoint = updates.length === 1 ? '/UPED/UpdateEndDate' : '/UPED/UpdateEndDatesBatch';
            const payload = updates.length === 1 ? updates[0] : updates;

            fetch(endpoint, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload),
            })
                .then((res) => res.json())
                .then((data) => {
                    ToggleLoading('hide');
                    bsCollapse.hide();

                    document.getElementById('promoDisplayIdSearch').value = '';
                    document.getElementById('promoDisplayIdSearch').focus();

                    console.log(`[2025-07-25 12:35 PM PST] Server Response:`, JSON.stringify(data, null, 2));

                    if (data.Status === 1) {
                        showNotifications('Success! Promo(s) updated.', 'Success');
                        loadUpedNotifications();
                    } else {
                        showNotifications(data.message || 'Update failed', 'Error');
                    }
                })
                .catch((err) => {
                    ToggleLoading('hide');
                    showNotification(`Error: ${err.message}`, 'Error');
                    console.error(`Fetch Error:`, err);
                });
        }
    });

    function showPromoDetailsInContainer(promoId, displayId) {
        const promoContainer = document.getElementById('promoDetailsContainer');
        promoContainer.innerHTML = '<p class="text-muted">Loading promo details...</p>';

        fetch('/UPED/GetPromoById', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ promoId, displayId })
        })
            .then(res => res.text())
            .then(html => {
                promoContainer.innerHTML = html;
                ToggleLoading('show');


                // Ensure the container is shown if collapsed
                bootstrap.Collapse.getOrCreateInstance(promoContainer).show();

                // Disable all inputs to prevent editing
                promoContainer.querySelectorAll('input, textarea, select, button.new-end-date').forEach(el => {
                    el.setAttribute('disabled', 'disabled');
                });

                // Hide the update button if still present
                const updateBtn = promoContainer.querySelector('#updateButton');
                if (updateBtn) {
                    updateBtn.style.display = 'none';
                }

                const validateBtn = promoContainer.querySelector("#validateTicketBtn");
                if (validateBtn) {
                    validateBtn.style.display = 'none';
                }

                ToggleLoading('hide');
            })
            .catch(err => {
                promoContainer.innerHTML = `<p class="text-danger">Error loading promo: ${err.message}</p>`;
                console.error(err);
            });
    }

    function updateLiveDateTime() {
        const now = new Date();
        const formatted = now.toLocaleString('en-US', {
            year: 'numeric',
            month: 'short',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit',
            hour12: true
        });
        document.getElementById('liveDateTime').textContent = formatted;
    }

    // Initial call + interval update every second
    updateLiveDateTime();
    setInterval(updateLiveDateTime, 1000);

    document.getElementById('promoDisplayIdSearch').addEventListener('input', function () {
        this.value = this.value.replace(/[^0-9;\/ ]/g, '');
        bsCollapse.hide();
    });

    document.getElementById('promoDisplayIdSearch').addEventListener('keydown', (e) => {
        if (e.key === 'Enter') {
            e.preventDefault();
            document.getElementById('searchButton').click();
        }
    });

    document.getElementById('ticketNo').addEventListener('keydown', (e) => {
        if (e.key === 'Enter') {
            e.preventDefault();
            document.getElementById('validateTicketBtn').click();
        }
    });

}());
