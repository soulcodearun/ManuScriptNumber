

// communicationrequest-edit.js
document.addEventListener("DOMContentLoaded", function () {

    /* =========================================================
       HELPERS
    ========================================================= */
    const el = id => document.getElementById(id);
    const q = s => document.querySelector(s);

    /* =========================================================
       ELEMENT REFERENCES
    ========================================================= */
    const form = q("form");

    const titleHidden = el("TitleHtml");
    const abstractHidden = el("AbstractHtml");

    /* =========================================================
       QUILL TOOLBAR
    ========================================================= */
    const toolbarOptions = [
        [{ font: [] }],
        [{ size: ['small', false, 'large', 'huge'] }],
        ['bold', 'italic', 'underline'],
        [{ list: 'ordered' }, { list: 'bullet' }],
        [{ align: [] }],
        ['link'],
        ['clean']
    ];

    /* =========================================================
       QUILL INIT FUNCTION
    ========================================================= */
    function initQuill(divId, hiddenInput, placeholder) {
        const div = el(divId);
        if (!div || !hiddenInput) return null;

        const quill = new Quill(div, {
            theme: "snow",
            modules: { toolbar: toolbarOptions },
            placeholder
        });

        // LOAD EXISTING HTML
        if (hiddenInput.value) {
            quill.clipboard.dangerouslyPasteHTML(hiddenInput.value);
        }

        // SYNC BACK
        quill.on("text-change", () => {
            hiddenInput.value = quill.root.innerHTML.trim();
        });

        return quill;
    }

    /* =========================================================
       MAIN QUILL EDITORS
    ========================================================= */
    const quillTitle = initQuill("quillTitle", titleHidden, "Enter title...");
    const quillAbstract = initQuill("quillAbstract", abstractHidden, "Enter abstract...");
    //END TITTLE AND ABSTRACT

    let authorListTypes = [];
    let mainAuthorTypes = []; 
    let pendingAuthorId = null;
    let pendingMainAuthorId = null;
    const jsonInput = document.getElementById("AuthorListTypesJson");
    if (jsonInput?.value) {
        authorListTypes = JSON.parse(jsonInput.value);
    }
   
    $("#mainAuthorsDropdown").on("change", function () {

        const selected = $(this).val() || [];

        selected.forEach(id => {

            if (mainAuthorTypes.some(a => a.AuthorId == id)) return;

            pendingMainAuthorId = id;

            $("#authorTypeDropdown").val("");
            $("#authorTypeModal").modal("show");
        });
    });
    function appendMainAuthorRow(author) {

        const name =
            $("#mainAuthorsDropdown option[value='" + author.AuthorId + "']").text();

        $("#selectedMainAuthorsTableBody").append(`
        <tr data-id="${author.AuthorId}">
            <td>${name}</td>
            <td>${author.AuthorType}</td>
            <td>
                <button type="button"
                        class="btn btn-danger btn-sm removeMainAuthorBtn"
                        data-id="${author.AuthorId}">
                    Remove
                </button>
            </td>
        </tr>
    `);
    }

    /*✅ 2️⃣ SAVE AUTHOR TYPE FROM MODAL(MAIN AUTHOR)*/
    $("#saveAuthorTypeBtn").off("click").on("click", function () {

        const type = $("#authorTypeDropdown").val();

        // 🔹 NORMAL AUTHORS
        if (pendingAuthorId) {

            const entry = {
                AuthorId: pendingAuthorId,
                AuthorType: type
            };

            authorListTypes.push(entry);
            appendAuthorRow(entry);

            pendingAuthorId = null;
        }

        // 🔹 MAIN AUTHORS
        else if (pendingMainAuthorId) {

            const entry = {
                AuthorId: pendingMainAuthorId,
                AuthorType: type
            };

            mainAuthorTypes.push(entry);
            appendMainAuthorRow(entry);   // UI only

            pendingMainAuthorId = null;
        }

        syncAuthorJson();
        syncMainAuthorJson();

        $("#authorTypeModal").modal("hide");
    });
    function syncMainAuthorJson() {
        $("#MainAuthorTypesJson").val(JSON.stringify(mainAuthorTypes));
    }

    //open modal
    $("#authorsDropdown").on("change", function () {

        const selected = $(this).val() || [];

        selected.forEach(id => {

            if (authorListTypes.some(a => a.authorId == id)) return;

            pendingAuthorId = id;
            pendingAuthorName =
                $("#authorsDropdown option[value='" + id + "']").text();

            $("#authorTypeDropdown").val("");
            $("#authorTypeModal").modal("show");
        });
    });
    $("#saveAuthorTypeBtn").on("click", function () {

        const type = $("#authorTypeDropdown").val();
        if (!type || !pendingAuthorId) {
            alert("Please select Author Type");
            return;
        }

        const entry = {
            AuthorId: pendingAuthorId,
            AuthorType: type
        };

        authorListTypes.push(entry);

        appendAuthorRow(entry);   // ✅ add ONE row only
        syncAuthorJson();

        pendingAuthorId = null;
        $("#authorTypeModal").modal("hide");
    });
    function appendAuthorRow(author) {

        const index = $("#selectedAuthorsTableBody tr").length;
        const name = $("#authorsDropdown option[value='" + author.AuthorId + "']").text();

        $("#selectedAuthorsTableBody").append(`
        <tr data-id="${author.AuthorId}">
            <td>${name}</td>

            <td>
                <select class="form-select authorTypeSelect"
                        data-id="${author.AuthorId}">
                    <option value="First" ${author.AuthorType === "First" ? "selected" : ""}>First</option>
                    <option value="Co-Author" ${author.AuthorType === "Co-Author" ? "selected" : ""}>Co-Author</option>
                    <option value="Corresponding" ${author.AuthorType === "Corresponding" ? "selected" : ""}>Corresponding</option>
                </select>

                <input type="hidden"
                       name="AuthorList[${index}].AuthorId"
                       value="${author.AuthorId}" />

                <input type="hidden"
                       name="AuthorList[${index}].AuthorType"
                       value="${author.AuthorType}" />
            </td>

            <td>
                <button type="button"
                        class="btn btn-danger btn-sm removeAuthorBtn"
                        data-id="${author.AuthorId}">
                    Remove
                </button>
            </td>
        </tr>
    `);
    }
    $(document).on("change", ".authorTypeSelect", function () {

        const id = $(this).data("id");
        const val = $(this).val();

        const author = authorListTypes.find(a => a.AuthorId == id);
        if (author) author.AuthorType = val;

        syncAuthorJson();
    });
    function syncAuthorJson() {
        $("#AuthorListTypesJson").val(JSON.stringify(authorListTypes));
    }

    //cancel modal
    $("#authorTypeModal").on("hidden.bs.modal", function () {
        if (pendingAuthorId) {
            $("#authorsDropdown option[value='" + pendingAuthorId + "']")
                .prop("selected", false);
            pendingAuthorId = null;
        }
    });


    function renderAuthorTable() {

        const tbody = $("#selectedAuthorsTableBody");
        tbody.empty();

        authorListTypes.forEach((a, i) => {

            const name =
                $("#authorsDropdown option[value='" + a.AuthorId + "']").text();

            tbody.append(`
            <tr data-id="${a.AuthorId}">
                <td>${name}</td>

                <td>
                    <select name="AuthorList[${i}].AuthorType"
                            class="form-select authorTypeSelect"
                            data-id="${a.AuthorId}">
                        <option value="First" ${a.AuthorType === "First" ? "selected" : ""}>First</option>
                        <option value="Co-Author" ${a.AuthorType === "Co-Author" ? "selected" : ""}>Co-Author</option>
                        <option value="Corresponding" ${a.AuthorType === "Corresponding" ? "selected" : ""}>Corresponding</option>
                    </select>

                    <input type="hidden"
                           name="AuthorList[${i}].AuthorId"
                           value="${a.AuthorId}" />
                </td>

                <td>
                    <button type="button"
                            class="btn btn-danger btn-sm removeAuthorBtn"
                            data-id="${a.AuthorId}">
                        Remove
                    </button>
                </td>
            </tr>
        `);
        });

        $("#AuthorListTypesJson").val(JSON.stringify(authorListTypes));
    }


    $(document).on("change", ".authorTypeSelect", function () {

        const id = $(this).data("id");
        const val = $(this).val();

        const author = authorListTypes.find(a => a.AuthorId == id);
        if (author) author.authorType = val;

        $("#AuthorListTypesJson").val(JSON.stringify(authorListTypes));
    });
    $(document).on("click", ".removeAuthorBtn", function () {

        const id = $(this).data("id");

        authorListTypes = authorListTypes.filter(a => a.AuthorId != id);

        $("#authorsDropdown option[value='" + id + "']").prop("selected", false);

        renderAuthorTable();
    });

    
    /* =========================================================
       SELECT2
    ========================================================= */
    if (window.jQuery && $.fn.select2) {
        $("#authorsDropdown, #mainAuthorsDropdown").select2({
            width: "100%",
            placeholder: "-- Select --"
        });
    }
    $("#mainAuthorsDropdown").on("change", function () {

        $("#mainAuthorsDropdown option:selected").each(function () {

            let id = $(this).val();
            let name = $(this).text().trim();

            // Avoid duplicates
            if (mainAuthorTypes.some(a => a.authorId == id)) return;

            currentAuthorId = id;
            currentAuthorName = name;
            currentListType = "main";

            $("#authorTypeModal").modal("show");
        });
    });
    // =======================================================
    // 2️⃣ WHEN SELECTING NORMAL AUTHORS (Authors List)
    // =======================================================
    $("#authorsDropdown").on("change", function () {

        $("#authorsDropdown option:selected").each(function () {

            let id = $(this).val();
            let text = $(this).text().trim();

            let name = text.split("(")[0].trim();
            let emailMatch = text.match(/\((.*?)\)/);
            let email = emailMatch ? emailMatch[1] : "";

            // Avoid duplicates
            if (authorListTypes.some(a => a.authorId == id)) return;

            currentAuthorId = id;
            currentAuthorName = name;
            currentListType = "list";

            $("#authorTypeModal").modal("show");
        });

        updateAuthorListTable();
    });
    // -------------------------
    // Utility: update Sci Auditor options (disables authors already selected)
    // -------------------------
    function updateSciAuditorOptions() {
        if (!$sciAuditorDropdown.length) return;

        const mainVals = $mainAuthorsDropdown.val() || [];
        const selVals = $authorsDropdown.val() || [];

        $sciAuditorDropdown.find('option').each(function () {
            const $opt = $(this);
            const val = $opt.attr('value');

            // treat empty string as not a valid author to disable
            const invalid = (val !== '' && (mainVals.includes(val) || selVals.includes(val)));

            if (invalid) {
                $opt.prop('disabled', true);
            } else {
                $opt.prop('disabled', false);
            }
        });

        // if currently selected is invalid, clear it
        const cur = $sciAuditorDropdown.val();
        if (cur && (mainVals.includes(cur) || selVals.includes(cur))) {
            $sciAuditorDropdown.val('').trigger('change');
        }
    }

    // bind update after select changes
    $mainAuthorsDropdown.on('change', updateSciAuditorOptions);
    $authorsDropdown.on('change', updateSciAuditorOptions);
    /* =========================================================
       SELECTED AUTHORS TABLE
    ========================================================= */
    function renderSelectedAuthorsTable() {
        if (!authorsDropdown || !selectedAuthorsTableBody) return;

        selectedAuthorsTableBody.innerHTML = "";

        Array.from(authorsDropdown.selectedOptions).forEach(opt => {
            const tr = document.createElement("tr");
            tr.dataset.id = opt.value;

            tr.innerHTML = `
                <td>${opt.text}</td>
                <td>
                    <select class="form-select authorTypeSelect">
                        <option value="First">First</option>
                        <option value="Co-Author">Co-Author</option>
                        <option value="Corresponding">Corresponding</option>
                    </select>
                </td>
                <td>
                    <button type="button" class="btn btn-danger btn-sm removeAuthorBtn">
                        Remove
                    </button>
                </td>
            `;
            selectedAuthorsTableBody.appendChild(tr);
        });

        syncAuthorJson();
    }

    function syncAuthorJson() {
        const data = [];
        q("#selectedAuthorsTableBody")?.querySelectorAll("tr").forEach(tr => {
            data.push({
                authorId: tr.dataset.id,
                authorType: tr.querySelector(".authorTypeSelect").value
            });
        });

        const hidden = el("AuthorListTypesJson");
        if (hidden) hidden.value = JSON.stringify(data);
    }
    // delegated remove author button handling (unselect from select2)
    $(document).on('click', '.remove-author', function (e) {
        const $tr = $(this).closest('tr');
        const aid = $tr.attr('data-author-id');
        if (!aid) {
            // fallback: remove row
            $tr.remove();
            return;
        }
        // unselect option in select2 and trigger change
        $authorsDropdown.find('option[value="' + aid + '"]').prop('selected', false);
        $authorsDropdown.trigger('change.select2'); // ensures Select2 updates
        $authorsDropdown.trigger('change'); // our change handler also runs
    });

    // =======================================================
    // 1️⃣ WHEN SELECTING MAIN AUTHORS
    // =======================================================
    $("#mainAuthorsDropdown").on("change", function () {

        $("#mainAuthorsDropdown option:selected").each(function () {

            let id = $(this).val();
            let name = $(this).text().trim();

            // Avoid duplicates
            if (mainAuthorTypes.some(a => a.authorId == id)) return;

            currentAuthorId = id;
            currentAuthorName = name;
            currentListType = "main";

            $("#authorTypeModal").modal("show");
        });
    });

    // =======================================================
    // 2️⃣ WHEN SELECTING NORMAL AUTHORS (Authors List)
    // =======================================================
    $("#authorsDropdown").on("change", function () {

        $("#authorsDropdown option:selected").each(function () {

            let id = $(this).val();
            let text = $(this).text().trim();

            let name = text.split("(")[0].trim();
            let emailMatch = text.match(/\((.*?)\)/);
            let email = emailMatch ? emailMatch[1] : "";

            // Avoid duplicates
            if (authorListTypes.some(a => a.authorId == id)) return;

            currentAuthorId = id;
            currentAuthorName = name;
            currentListType = "list";

            $("#authorTypeModal").modal("show");
        });

        updateAuthorListTable();
    });

    // =======================================================
    // 3️⃣ SAVE AUTHOR TYPE (APPLIES TO BOTH LISTS)
    // =======================================================
    $("#saveAuthorTypeBtn").on("click", function () {

        let type = $("#authorTypeDropdown").val();
        if (!type) {
            alert("Please select Author Type");
            return;
        }

        let entry = {
            authorId: currentAuthorId,
            authorName: currentAuthorName,
            authorType: type
        };

        if (currentListType === "main") {
            mainAuthorTypes.push(entry);
            $("#mainAuthorsJson").val(JSON.stringify(mainAuthorTypes));
        } else if (currentListType === "list") {
            authorListTypes.push(entry);
            $("#authorListJson").val(JSON.stringify(authorListTypes));
            updateAuthorListTable();
        }

        $("#authorTypeModal").modal("hide");
    });

    

    // =======================================================
    // 5️⃣ REMOVE NORMAL AUTHOR
    // =======================================================
    $(document).on("click", ".remove-author", function () {
        let id = $(this).data("id");

        authorListTypes = authorListTypes.filter(a => a.authorId != id);
        $("#authorsDropdown option[value='" + id + "']").prop("selected", false);

        updateAuthorListTable();
    });
    /* =========================================================
       CONTRIBUTIONS
    ========================================================= */
    const quillContributions = {};
    const addedAuthors = new Set();

    function addContributionRow(authorId, authorName, html = "", id = 0) {
        if (addedAuthors.has(authorId)) return;

        const index = contributionTableBody.children.length;
        const tr = document.createElement("tr");
        tr.dataset.authorId = authorId;

        tr.innerHTML = `
            <td class="text-center">${authorName}</td>
            <td>
                <div id="contrib-${authorId}" style="height:100px"></div>
                <input type="hidden" name="AuthorContributions[${index}].Id" value="${id}">
                <input type="hidden" name="AuthorContributions[${index}].AuthorId" value="${authorId}">
                <input type="hidden" name="AuthorContributions[${index}].ContributionHtml" id="hidden-${authorId}">
            </td>
            <td class="text-center">
                <button type="button" class="btn btn-danger btn-sm remove-contribution" data-id="${authorId}">
                    <i class="bi bi-trash"></i>
                </button>
            </td>
        `;

        contributionTableBody.appendChild(tr);

        const quill = new Quill(`#contrib-${authorId}`, {
            theme: "snow",
            modules: { toolbar: toolbarOptions }
        });

        if (html) quill.clipboard.dangerouslyPasteHTML(html);

        quill.on("text-change", () => {
            el(`hidden-${authorId}`).value = quill.root.innerHTML;
        });

        quillContributions[authorId] = quill;
        addedAuthors.add(authorId);
        renumberContributions();
    }

    function renumberContributions() {
        Array.from(contributionTableBody.children).forEach((tr, i) => {
            tr.querySelector("input[name$='.Id']").name = `AuthorContributions[${i}].Id`;
            tr.querySelector("input[name$='.AuthorId']").name = `AuthorContributions[${i}].AuthorId`;
            tr.querySelector("input[name$='.ContributionHtml']").name = `AuthorContributions[${i}].ContributionHtml`;
        });
    }

    contributionTableBody?.addEventListener("click", e => {
        const btn = e.target.closest(".remove-contribution");
        if (!btn) return;

        const id = btn.dataset.id;
        delete quillContributions[id];
        addedAuthors.delete(id);
        btn.closest("tr").remove();
        renumberContributions();
    });

    /* =========================================================
       AUTHOR DROPDOWN EVENTS
    ========================================================= */
    function onAuthorsChange() {
        renderSelectedAuthorsTable();

        const selectedIds = Array.from(authorsDropdown.selectedOptions).map(o => o.value);

        // remove deselected contributions
        Array.from(addedAuthors).forEach(id => {
            if (!selectedIds.includes(id)) {
                q(`tr[data-author-id="${id}"]`)?.remove();
                addedAuthors.delete(id);
                delete quillContributions[id];
            }
        });
    }

    authorsDropdown?.addEventListener("change", onAuthorsChange);
    $("#authorsDropdown")?.on("change", onAuthorsChange);

    /* =========================================================
       ADD CONTRIBUTION VIA DROPDOWN
    ========================================================= */
    singleAuthorDropdown?.addEventListener("change", function () {
        const id = this.value;
        if (!id) return;

        const name = this.options[this.selectedIndex].text;
        addContributionRow(id, name);
        this.value = "";
    });

    /* =========================================================
       FORM SUBMIT
    ========================================================= */
    form?.addEventListener("submit", function () {

        if (quillTitle) titleHidden.value = quillTitle.root.innerHTML.trim();
        if (quillAbstract) abstractHidden.value = quillAbstract.root.innerHTML.trim();

        Object.keys(quillContributions).forEach(id => {
            el(`hidden-${id}`).value = quillContributions[id].root.innerHTML;
        });

        renumberContributions();
        syncAuthorJson();
    });

    /* =========================================================
       INITIAL LOAD
    ========================================================= */
    renderSelectedAuthorsTable();
});
$(document).ready(function () {
    $('#mainAuthorsDropdown').select2({
        placeholder: "-- Select Communicating Authors --",
        allowClear: false
    });
});
$(document).ready(function () {
    $('#authorsDropdown').select2({
        placeholder: "-- Select Communicating Authors --",
        allowClear: false
    });
});