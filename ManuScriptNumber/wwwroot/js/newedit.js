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

        