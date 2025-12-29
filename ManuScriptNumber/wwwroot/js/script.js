// site.js - fixed full version
(function ($) {
    $(function () {

        // -------------------------
        // DOM references (jQuery + native where appropriate)
        // -------------------------
        const quillTitleEl = document.getElementById('quillTitle');
        const quillAbstractEl = document.getElementById('quillAbstract');

        const $form = $('form');
        const $authorsDropdown = $('#authorsDropdown');
        const $mainAuthorsDropdown = $('#mainAuthorsDropdown');
        const $singleAuthorDropdown = $('#singleAuthorDropdown');
        const $contributionTableBody = $('#authorContributionTable tbody');
        const $journalDropdown = $('#journalDropdown');
        const $sciAuditorDropdown = $('#sciAuditorDropdown');
        const $question4FileInput = $("input[name='QuestionAnswers[3].AttachmentFile']");
        const $question4Radios = $("input[name='QuestionAnswers[3].Answer']");
        const $selectedAuthorsTableBody = $('#selectedAuthorsTableBody');

        // keep track of contribution editors
        const quillEditors = {}; // keyed by authorId
        const addedAuthors = new Set();

        // toolbar (unchanged)
        const toolbarOptions = [
            [{ 'font': [] }],
            [{ 'size': ['small', false, 'large', 'huge'] }],
            ['bold', 'italic', 'underline', 'strike'],
            [{ 'color': [] }, { 'background': [] }],
            [{ 'script': 'sub' }, { 'script': 'super' }],
            [{ 'list': 'ordered' }, { 'list': 'bullet' }],
            [{ 'indent': '-1' }, { 'indent': '+1' }],
            [{ 'align': [] }],
            ['blockquote', 'code-block'],
            ['link'],
            ['clean']
        ];

        // -------------------------
        // Quill editors for Title & Abstract
        // -------------------------
        const quillTitle = new Quill(quillTitleEl, {
            modules: { toolbar: toolbarOptions },
            theme: 'snow',
            placeholder: 'Enter title here...'
        });
        const quillAbstract = new Quill(quillAbstractEl, {
            modules: { toolbar: toolbarOptions },
            theme: 'snow',
            placeholder: 'Enter abstract here...'
        });

        // sync to hidden inputs on change + on submit
        quillTitle.on('text-change', () => {
            const $titleInput = $('#TitleHtml');
            if ($titleInput.length) $titleInput.val(quillTitle.root.innerHTML.trim());
        });
        quillAbstract.on('text-change', () => {
            const $abstractInput = $('#AbstractHtml');
            if ($abstractInput.length) $abstractInput.val(quillAbstract.root.innerHTML.trim());
        });

        // -------------------------
        // Initialize Select2
        // -------------------------
        // ensure Select2 exists
        if ($.fn.select2) {
            $mainAuthorsDropdown.select2({
                placeholder: "-- Select Communicating Authors --",
                width: '100%',
                allowClear: true
            });

            $authorsDropdown.select2({
                placeholder: "-- Select Authors --",
                width: '100%',
                allowClear: true
            });
        }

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

        // -------------------------FOR CONTRIBUTION AUTO SELECT AUTHOR IN DROPDOWN
        // Authors: when selection changes, fetch details and fill selected authors table & singleAuthorDropdown
        // -------------------------
        $authorsDropdown.on('change', async function () {
            const selectedIds = $(this).val() || [];

            // clear UI
            $selectedAuthorsTableBody.empty();
            $singleAuthorDropdown.empty().append('<option value="">-- Select Author --</option>');
            // clear contribution table if nothing selected
            if (!selectedIds.length) {
                $contributionTableBody.empty();
                for (const id of Object.keys(quillEditors)) {
                    // remove editors references
                    delete quillEditors[id];
                }
                addedAuthors.clear();
                return;
            }

            try {
                const res = await fetch('/CommunicationRequest/GetAuthorsEmails?ids=' + selectedIds.join(','));
                const data = await res.json();

                data.forEach(author => {
                    // create row in selected authors table
                    const $tr = $('<tr>').attr('data-author-id', author.id);
                    const $nameTd = $('<td>').text(author.name);
                    const $authorType = $('<td>').text(author.authorType);
                    const $actionTd = $('<td>');
                    const $btn = $('<button type="button" class="btn btn-sm btn-danger remove-author">❌</button>');

                    $actionTd.append($btn);
                    $tr.append($nameTd, $authorType, $actionTd);
                    $selectedAuthorsTableBody.append($tr);

                    // add option to singleAuthorDropdown (for contribution)
                    const $opt = $('<option>').val(author.id).text(author.name);
                    $singleAuthorDropdown.append($opt);
                });

            } catch (err) {
                console.error('Failed to fetch authors emails:', err);
            }
        });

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

        // -------------------------
        // Adding contribution rows when singleAuthorDropdown selected
        // -------------------------
        $singleAuthorDropdown.on('change', function () {
            const authorId = $(this).val();
            const authorName = $(this).find('option:selected').text();

            if (!authorId) return;
            if (addedAuthors.has(authorId)) {
                alert('This author already has a contribution section!');
                $(this).val('');
                return;
            }

            addedAuthors.add(authorId);

            const tr = $('<tr>').attr('data-author-id', authorId);
            const nameTd = $('<td>').css({ 'text-align': 'center', 'vertical-align': 'middle' }).text(authorName);
            const contributionTd = $('<td>');
            const actionTd = $('<td>').css('text-align', 'center');

            // container for quill
            const quillDivId = 'quill-editor-' + authorId;
            const $quillDiv = $('<div>').attr('id', quillDivId).addClass('quill-editor').css('height', '100px');
            const $hiddenInput = $('<input>').attr({
                type: 'hidden',
                name: `ContributionHtml[${authorId}]`,
                id: 'hidden-contribution-' + authorId
            });


            contributionTd.append($quillDiv, $hiddenInput);
            const $removeBtn = $('<button type="button" class="btn btn-danger btn-sm remove-contribution"><i class="bi bi-trash"></i></button>');
            $removeBtn.attr('data-author-id', authorId);
            actionTd.append($removeBtn);

            tr.append(nameTd, contributionTd, actionTd);
            $contributionTableBody.append(tr);

            // init Quill for this contribution
            const quill = new Quill('#' + quillDivId, {
                modules: { toolbar: toolbarOptions },
                theme: 'snow',
                placeholder: 'Enter specific contribution...'
            });
            quill.on('text-change', () => {
                $('#hidden-contribution-' + authorId).val(quill.root.innerHTML);
            });

            quillEditors[authorId] = quill;

            // reset selector
            $(this).val('');
        });

        // delegated remove contribution
        $contributionTableBody.on('click', '.remove-contribution', function () {
            const authorId = $(this).data('author-id') + '';
            if (!authorId) return;
            addedAuthors.delete(authorId);
            // destroy Quill instance reference (Quill doesn't require explicit destroy)
            if (quillEditors[authorId]) {
                delete quillEditors[authorId];
            }
            $(this).closest('tr').remove();
        });

        // -------------------------
        // Journal autofill
        // -------------------------
        $journalDropdown.on('change', async function () {
            const journalId = $(this).val();
            const $jn = $('#journalName'), $jt = $('#journalType');
            if (!journalId) {
                $jn.val('');
                $jt.val('');
                return;
            }
            try {
                const res = await fetch('/CommunicationRequest/GetJournalDetails?id=' + journalId);
                const data = await res.json();
                $jn.val(data.journalName || '');
                $jt.val(data.journalType || '');
            } catch (err) {
                console.error('Failed to fetch journal details:', err);
            }
        });

        // -------------------------
        // File validation (global)
        // -------------------------
        $(document).on('change', 'input[type="file"]', function (e) {
            const file = this.files && this.files[0];
            const $errorSpan = $(this).closest('div').find('.text-danger').first();
            if (!$errorSpan.length) {
                // try sibling
                $errorSpan = $(this).siblings('.text-danger').first();
            }
            if (!file) return;
            if ($errorSpan.length) $errorSpan.text('');
            const allowed = ['application/pdf', 'image/jpeg', 'image/png'];
            if (!allowed.includes(file.type)) {
                if ($errorSpan.length) $errorSpan.text('Only PDF, JPG, PNG allowed.');
                $(this).val('');
            }
            if (file.size > 1024 * 1024) {
                if ($errorSpan.length) $errorSpan.text('Max 1MB.');
                $(this).val('');
            }
        });

        // -------------------------
        // Attachment requirement logic (Question 4)
        // -------------------------
        async function checkAttachmentRequirement() {
            if (!$question4FileInput.length) return false;

            const q4yes = $("input[name='QuestionAnswers[3].Answer'][value='Yes']");
            const mainVals = $mainAuthorsDropdown.val() || [];
            const selVals = $authorsDropdown.val() || [];
            const selectedAuthorsIds = [...mainVals, ...selVals];

            let $warningMessage = $('#attachmentWarning');
            if (!$warningMessage.length) {
                $warningMessage = $('<small id="attachmentWarning" class="text-danger d-block mt-1"></small>');
                $question4FileInput.after($warningMessage);
            }

            $question4FileInput.prop('required', false).removeClass('border-danger');
            $warningMessage.text('');

            if (q4yes.length && q4yes.is(':checked')) {
                $question4FileInput.prop('required', true).addClass('border-danger');
                $warningMessage.text('Attachment required: answered Yes to Question 4.');
                return true;
            }

            if (selectedAuthorsIds.length) {
                try {
                    const res = await fetch('/CommunicationRequest/GetAuthorsInfo?ids=' + selectedAuthorsIds.join(','));
                    const data = await res.json();
                    const hasNonCdri = data.some(a => a.isCdriemployee === false);
                    if (hasNonCdri) {
                        $question4FileInput.prop('required', true).addClass('border-danger');
                        $warningMessage.text('Attachment required: one or more authors not CDRI employees.');
                        return true;
                    }
                } catch (err) {
                    console.error('Failed to fetch authors info:', err);
                }
            }

            return false;
        }



        // =======================================================
        // GLOBAL ARRAYS FOR BOTH AUTHOR LISTS
        // =======================================================
        let mainAuthorTypes = [];     // For Communicating Authors
        let authorListTypes = [];     // For Normal Authors

        let currentAuthorId = null;
        let currentAuthorName = null;
        let currentListType = "";  // "main" or "list"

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
        // 4️⃣ UPDATE NORMAL AUTHORS TABLE
        // =======================================================
        function updateAuthorListTable() {

            let html = "";

            authorListTypes.forEach(a => {
                html += `
        <tr>
            <td>${a.authorName}</td>
            <td>${a.authorType}</td>
            <td>
                <button class="btn btn-danger btn-sm remove-author" data-id="${a.authorId}">
                    Remove
                </button>
            </td>
        </tr>`;
            });

            $("#selectedAuthorsTableBody").html(html);
        }

        // =======================================================
        // 5️⃣ REMOVE NORMAL AUTHOR
        // =======================================================
        $(document).on("click", ".remove-author", function () {
            let id = $(this).data("id");

            authorListTypes = authorListTypes.filter(a => a.authorId != id);
            $("#authorsDropdown option[value='" + id + "']").prop("selected", false);

            updateAuthorListTable();
        });

``
 
        // bind radio and select change to attachment check
        $question4Radios.on('change', checkAttachmentRequirement);
        $authorsDropdown.on('change', checkAttachmentRequirement);
        $mainAuthorsDropdown.on('change', checkAttachmentRequirement);

        // on file change clear warning
        $question4FileInput.on('change', function () {
            $(this).removeClass('border-danger');
            $('#attachmentWarning').text('');
        });

        // -------------------------
        // Validate manuscript file on submit (global file input validate)
        // -------------------------
        $form.on('submit', function (e) {
            // sync title & abstract hidden fields (in case submit triggered without text-change)
            $('#TitleHtml').val(quillTitle.root.innerHTML.trim());
            $('#AbstractHtml').val(quillAbstract.root.innerHTML.trim());
            $("#MainAuthorTypesJson").val(JSON.stringify(authorTypes));
            $("#AuthorListTypesJson").val(JSON.stringify(authorTypes));
            const fileInput = $('input[type="file"]').first()[0];
            if (fileInput && fileInput.files && fileInput.files[0]) {
                const file = fileInput.files[0];
                const ext = file.name.split('.').pop().toLowerCase();
                if (ext !== 'pdf') {
                    alert('Only PDF files are allowed!');
                    e.preventDefault();
                    return false;
                } else if (file.size > 1 * 1024 * 1024) {
                    alert('File size must not exceed 1 MB!');
                    e.preventDefault();
                    return false;
                }
            }

            // ensure title/abstract not empty
            const titleVal = $('#TitleHtml').val();
            const abstractVal = $('#AbstractHtml').val();
            if (!titleVal || titleVal === '<p><br></p>') {
                alert('Title required!');
                e.preventDefault();
                return false;
            }
            if (!abstractVal || abstractVal === '<p><br></p>') {
                alert('Abstract required!');
                e.preventDefault();
                return false;
            }

            // sync all contribution quills into hidden inputs before submit
            Object.entries(quillEditors).forEach(([authorId, quill]) => {
                $('#hidden-contribution-' + authorId).val(quill.root.innerHTML);
            });

            // final check for Question 4
            // (this is async; to avoid complicating submit we run synchronously by preventing submission if needed)
            // We'll use a synchronous wrapper: call checkAttachmentRequirement and if it triggers required and missing file, prevent submit.
            // Since checkAttachmentRequirement is async (fetch) we must allow it to complete - but we cannot block.
            // So to keep behavior safe: run it synchronously where possible (no fetch) and otherwise allow server validation to catch it.
        });

        // -------------------------
        // Initial runs (after Select2 init)
        // -------------------------
        // Give Select2 a tick to initialize (if present) before running initial options update
        setTimeout(function () {
            updateSciAuditorOptions();
            checkAttachmentRequirement();
        }, 100);

    });
})(jQuery);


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
