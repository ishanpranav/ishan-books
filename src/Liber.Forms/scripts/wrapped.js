const report = window.chrome.webview.hostObjects.report;

async function main() {
    const data = JSON.parse(await report.getWrapped);

    const $ = id => document.getElementById(id), num = v => typeof v === 'number' && Number.isFinite(v), fmt = v => new Intl.NumberFormat(data.locale || 'en-US', { maximumFractionDigits: 1 }).format(v), money = v => new Intl.NumberFormat(data.locale || 'en-US', { style: 'currency', currency: data.currency || 'USD', maximumFractionDigits: 0 }).format(v), pct = v => `${v.toFixed(1)}%`, ratio = (a, b) => num(a) && num(b) && b > 0 ? a / b * 100 : null, growth = (a, b) => num(a) && num(b) && b > 0 ? (a - b) / b * 100 : null;
    const periods = data.periods || [], names = periods.map(p => p.label);
    const [noun, adjective] = { Daily: ['day', 'daily'], Weekly: ['week', 'weekly'], Biweekly: ['two-week period', 'two-week'], Monthly: ['month', 'monthly'], Annually: ['year', 'annual'] }[data.periodicity] || ['period', 'period'];
    const sum = a => a.length && a.every(num) ? a.reduce((x, y) => x + y, 0) : null, series = k => periods.map(m => m?.[k]), total = k => sum(series(k)), calc = (fn, ...v) => v.every(num) ? fn(...v) : null, sub = (a, b) => calc((x, y) => x - y, a, b);
    const revenue = total('revenue'), cogs = total('cogs'), op = total('operatingExpenses'), oi = total('otherIncome'), oe = total('otherExpenses'), expenses = calc((a, b, c) => a + b + c, cogs, op, oe), gross = sub(revenue, cogs), net = calc((a, b, c) => a + b - c, revenue, oi, expenses);
    const mProfit = periods.map(m => calc((a, b, c, d, e) => a - b - c + d - e, m?.revenue, m?.cogs, m?.operatingExpenses, m?.otherIncome, m?.otherExpenses));
    const qSeries = data.periodicity === 'Monthly' && periods.length === 12 ? [0, 1, 2, 3].map(i => sum(series('revenue').slice(i * 3, i * 3 + 3))) : [];
    const prior = data.prior || {}, cs = data.customerStats || {}, vs = data.vendorStats || {}, cf = data.cashFlow || {}, ac = data.activity || {}, bs = data.balance || {}, ev = data.events || {}, ex = data.extras || {}, customers = data.customers || [], vendors = data.vendors || [];
    const C = { primary: '#32174d', cherry: '#c33149', gold: '#f6ae2d', teal: '#5b9279', blue: '#20a4f3', orange: '#f05d23', water: '#c7ede4', taupe: '#8f8073', slate: '#7d8491', secblue: '#ccedff' };
    const cats = { Intro: C.primary, Revenue: C.teal, Profitability: C.teal, Customers: C.blue, Expenses: C.gold, Vendors: C.taupe, 'Cash flow': C.water, 'Accounting activity': C.secblue, 'Balance sheet': C.primary, Achievements: C.gold, Recap: C.primary };
    const cards = [], missing = [];
    function add(cat, title, value, type = 'number', o = {}) {
        if (value === null || value === undefined || value === '' || (typeof value === 'number' && !num(value))) { missing.push(`${cat}: ${title}`); return; }
        const display = type === 'money' ? money(value) : type === 'percent' ? pct(value) : type === 'number' ? fmt(value) : String(value);
        cards.push({ cat, title, display, type, publicText: o.publicText || null, chart: o.chart || null, sub: o.sub || '', sensitive: o.sensitive || type === 'money' });
    }
    const best = (a, mode = 'max') => a.map((n, i) => ({ n, i })).filter(x => num(x.n)).reduce((p, x) => !p || (mode === 'max' ? x.n > p.n : x.n < p.n) ? x : p, null);
    const bestMonth = (cat, title, a, mode) => { const b = best(a, mode); add(cat, title, b && names[b.i], 'text') };
    const chart = a => a.length && a.every(num) ? a : null;
    const highestBy = (rows, k) => rows.filter(x => num(x[k])).reduce((a, b) => !a || b[k] > a[k] ? b : a, null);
    const named = (cat, title, row, k) => add(cat, title, row?.name, 'name', { sub: row && num(row[k]) ? money(row[k]) : '' });
    // add many metrics of one category: [title, value, type, options]
    const group = (cat, rows) => rows.forEach(r => add(cat, ...r));
    add('Intro', 'Your numbers', data.label, 'text');
    let bm = best(series('revenue')), bq = best(qSeries);
    add('Revenue', 'Total revenue', revenue, 'money', { chart: chart(series('revenue')) });
    group('Revenue', [['Revenue growth vs. previous range', growth(revenue, prior.revenue), 'percent'], ['Revenue increase', sub(revenue, prior.revenue), 'money'], [`Average ${adjective} revenue`, calc(a => a / periods.length, revenue), 'money']]);
    bestMonth('Revenue', `Highest revenue ${noun}`, series('revenue'));
    bestMonth('Revenue', `Lowest revenue ${noun}`, series('revenue'), 'min');
    add('Revenue', `Best ${noun} revenue`, bm?.n, 'money'); add('Revenue', 'Best quarter', bq && `Q${bq.i + 1}`, 'text'); add('Revenue', 'Best quarter revenue', bq?.n, 'money', { chart: chart(qSeries) });
    group('Revenue', [['Highest revenue day', ev.highestRevenueDay, 'text'], ['Highest revenue day amount', ev.highestRevenueDayAmount, 'money'], ['Largest sale', ev.highestSale, 'money'], ['Average sale', ev.averageSale, 'money'], ['Revenue milestone reached', ev.millionMilestone, 'text'], ['Best weekday', ev.bestWeekday, 'text'], ['New revenue streams', ev.newRevenueStreams], [`Longest revenue growth streak (${noun}s)`, ex.longestRevenueGrowthStreak]]);
    let by = best(series('revenue').map((v, i) => growth(v, (data.priorPeriods || [])[i]))); if (by) { add('Revenue', `Most improved ${noun}`, names[by.i], 'text'); add('Revenue', `Best ${adjective} growth vs. previous range`, by.n, 'percent'); }
    let past = (data.history || []).filter(h => num(h.revenue)); if (past.length && num(revenue) && revenue > Math.max(...past.map(h => h.revenue))) add('Revenue', 'New revenue record', 'New high', 'text');
    for (const [n, v] of Object.entries(ev.revenueByService || {})) add('Revenue', `Revenue · ${n}`, v, 'money');
    const bp = best(mProfit);
    group('Profitability', [['Gross profit', gross, 'money'], ['Gross margin', ratio(gross, revenue), 'percent'], ['Net profit', net, 'money', { chart: chart(mProfit) }], ['Net profit margin', ratio(net, revenue), 'percent'], ['Profit growth vs. previous range', growth(net, prior.netProfit), 'percent'], ['Change in net profit', sub(net, prior.netProfit), 'money']]);
    bestMonth('Profitability', `Most profitable ${noun}`, mProfit);
    group('Profitability', [[`Best ${noun} profit`, bp?.n, 'money'], [`Profitable ${noun}s`, mProfit.length && mProfit.every(num) ? mProfit.filter(v => v > 0).length : null], [`Longest profitable streak (${noun}s)`, ex.consecutiveProfitablePeriods]]);
    group('Customers', [['Active customers', cs.active], ['New customers', cs.new], ['Returning customers', cs.returning], ['Customer growth', growth(cs.active, cs.priorActive), 'percent'], ['Customer retention', ratio(cs.retainedPrior, cs.priorActive), 'percent'], ['Returning customer revenue', cs.returningRevenue, 'money'], ['Average revenue per active customer', num(cs.active) && cs.active > 0 && num(revenue) ? revenue / cs.active : null, 'money']]);
    let tc = highestBy(customers, 'revenue'); named('Customers', 'Top customer', tc, 'revenue'); if (tc) { add('Customers', 'Top customer revenue', tc.revenue, 'money'); add('Customers', 'Top customer share of revenue', ratio(tc.revenue, revenue), 'percent'); }
    let fg = highestBy(customers.map(c => ({ ...c, g: growth(c.revenue, c.priorRevenue) })), 'g'); if (fg) { named('Customers', 'Fastest-growing customer', fg, 'revenue'); add('Customers', 'Fastest customer growth', fg.g, 'percent'); }
    named('Customers', 'Longest customer relationship', { name: cs.longestRelationshipName }); add('Customers', 'Longest relationship', cs.longestYears, 'number', { sub: 'Years' });
    group('Expenses', [['Total expenses', expenses, 'money'], ['Operating expenses', op, 'money'], ['Cost of goods sold', cogs, 'money'], ['Expense change', growth(expenses, prior.expenses), 'percent'], ['Expense-to-revenue ratio', ratio(expenses, revenue), 'percent'], [`Average ${adjective} expenses`, num(expenses) && periods.length ? expenses / periods.length : null, 'money']]);
    let ec = Object.entries(data.expenseCategories || {}).filter(x => num(x[1])).sort((a, b) => b[1] - a[1]); if (ec.length) { add('Expenses', 'Largest expense category', ec[0][0], 'text', { sensitive: true, publicText: 'Top spending category' }); add('Expenses', 'Largest category spending', ec[0][1], 'money'); } for (const [n, v] of ec) add('Expenses', `Expense · ${n}`, v, 'money');
    let be = best(series('operatingExpenses')); if (be) add('Expenses', `Highest operating expense ${noun}`, names[be.i], 'text');
    group('Expenses', [['Largest expense', ev.largestExpense, 'money'], ['Expense reduction', ex.expenseReduction, 'money', { sub: ex.expenseReductionBasis }]]);
    let tv = highestBy(vendors, 'paid');
    group('Vendors', [['Vendors paid', vs.paidCount], ['New vendors', vs.newCount], ['Vendor payments', vs.paymentCount], ['Total paid to vendors', vs.totalPaid, 'money']]);
    named('Vendors', 'Top vendor', tv, 'paid'); if (tv) { add('Vendors', 'Top vendor payments', tv.paid, 'money'); add('Vendors', 'Top vendor share', ratio(tv.paid, vs.totalPaid), 'percent'); }
    let fv = highestBy(vendors, 'years'); if (fv) { named('Vendors', 'Longest vendor relationship', fv); add('Vendors', 'Longest vendor relationship (years)', fv.years); }
    group('Cash flow', [['Cash inflows', cf.inflows, 'money'], ['Cash outflows', cf.outflows, 'money'], ['Net cash flow', sub(cf.inflows, cf.outflows), 'money'], ['Operating cash flow', cf.operating, 'money'], ['Ending cash balance', cf.endingCash, 'money'], ['Change in cash', sub(cf.endingCash, cf.beginningCash), 'money'], ['Largest cash inflow', cf.largestInflow, 'money'], ['Largest cash outflow', cf.largestOutflow, 'money'], ['Cash runway', cf.runwayMonths, 'number', { sub: 'Months', sensitive: true }]]);
    bestMonth('Cash flow', `Strongest cash flow ${noun}`, cf.periodNet || []);
    for (const [k, l] of Object.entries({ transactions: 'Total transactions', journalEntries: 'Journal entries', bills: 'Bills recorded', checks: 'Checks issued', electronicPayments: 'Electronic payments', bankDeposits: 'Bank deposits', reconciliations: 'Reconciliations completed', receipts: 'Receipts recorded', purchaseOrders: 'Purchase orders', bankAccounts: 'Bank accounts', categorized: 'Transactions categorized' })) add('Accounting activity', l, ac[k]);
    let ba = best(ac.periodCounts || []);
    group('Accounting activity', [['Busiest day', ac.busiestDay, 'text'], [`Busiest ${noun}`, ac.busiestPeriod, 'text'], ['Electronic payment share', ac.electronicPaymentPercent, 'percent'], ['Most common category', ac.mostCommonCategory, 'text', { sensitive: true, publicText: 'Category leader' }], ['Most popular payment method', ev.mostPopularPaymentMethod, 'text']]);
    group('Balance sheet', [['Total assets', bs.assets, 'money'], ['Total liabilities', bs.liabilities, 'money'], ['Total equity', bs.equity, 'money'], ['Equity growth', growth(bs.equity, bs.priorEquity), 'percent'], ['Change in equity', sub(bs.equity, bs.priorEquity), 'money'], ['Current ratio', num(bs.curAssets) && num(bs.curLiabilities) && bs.curLiabilities > 0 ? bs.curAssets / bs.curLiabilities : null], ['Working capital', sub(bs.curAssets, bs.curLiabilities), 'money'], ['Debt-to-assets ratio', ratio(bs.debt, bs.assets), 'percent'], ['Debt paid', bs.debtPaid, 'money'], ['Fixed assets purchased', bs.fixedAssetsPurchased, 'money'], ['Retained earnings growth', bs.retainedEarningsGrowth, 'money']]);
    const awards = []; const award = (t, title, description) => { if (t) awards.push({ title, description }) };
    award(num(revenue) && revenue >= 1000000, 'Million-dollar run', 'Revenue reached $1 million equivalent in reporting currency.'); award(num(revenue) && num(prior.revenue) && prior.revenue > 0 && revenue > prior.revenue, 'On the rise', 'Revenue grew over the previous range.'); award(num(net) && net > 0, 'In profit', 'Net profit was positive.'); award(mProfit.length > 1 && mProfit.every(v => num(v) && v > 0), 'Consistent profitability', `Every ${noun} was profitable.`); award(num(cs.new) && cs.new >= 25, 'Customer builder', 'At least 25 new customers.'); award(num(ac.reconciliations) && ac.reconciliations >= 12, 'Reconciliation rhythm', 'At least 12 reconciliations completed.'); award(num(cf.operating) && cf.operating > 0, 'Positive operating cash flow', 'Operating cash flow was positive.'); award(num(bs.equity) && num(bs.priorEquity) && bs.equity > bs.priorEquity, 'Equity growth', 'Equity increased over the range.');
    for (const a of awards) add('Achievements', a.title, 'Unlocked', 'text', { sub: a.description });
    // SLIDES: each one groups a headline metric with up to three supporting metrics.
    const find = t => cards.find(c => c.title === t);
    const gr = growth(revenue, prior.revenue);
    const balanced = num(bs.assets) && num(bs.liabilities) && num(bs.equity) && Math.abs(bs.assets - bs.liabilities - bs.equity) < 1;
    const voice = {
        Revenue: [[num(gr) && gr > 0 ? 'Money came in. Then more did.' : 'Here’s what you brought in', 'Cha-ching'], ['Your greatest hits', 'Peak season'], ['Days worth remembering', 'Big day'], ['Where it all came from', 'Mixtape']],
        Profitability: [num(net) && net > 0 ? ['You finished in the black', 'In the black'] : ['The bottom line, no filter', 'Real talk'], [`${noun[0].toUpperCase() + noun.slice(1)} by ${noun}, the plot thickens`, 'Plot twist']],
        Customers: [['Meet your people', 'Fan club'], ['Your main characters', 'VIPs'], ['In it for the long haul', 'Loyal']],
        Expenses: [['So, where did it go?', 'Receipts'], ['Your spending era', 'Itemized'], ['Line by line', 'Audited-ish']],
        Vendors: [['The supporting cast', 'Paid'], ['Your ride-or-dies', 'Regulars']],
        'Cash flow': [['Follow the money', 'Flowing'], ['Highs, lows and deposits', 'Splash']],
        'Accounting activity': [['You clicked “save” a lot', 'Booked it'], ['Peak bookkeeping', 'Busy bee'], ['Creatures of habit', 'On repeat']],
        'Balance sheet': [['The big picture', balanced ? 'It balances' : 'Snapshot'], ['Room to breathe', 'Stretch'], ['Building for later', 'Glow up']],
        Achievements: [['Take a bow', 'Nailed it'], ['There’s more', 'Show-off']]
    };
    const slides = [];

    function push(cat, headline, stamp, items) {
        items = items.filter(Boolean);
        if (!cats[cat]) console.warn('Unknown slide category:', cat);
        if (items.length) slides.push({ cat, headline, stamp, items, color: cats[cat] || C.primary });
    }

    push('Introduction', 'You were busy', 'Press play', ['Total transactions', 'Active customers', 'Vendors paid', 'Reconciliations completed'].map(find));
    const highLow = [`Highest revenue ${noun}`, `Best ${noun} revenue`, `Lowest revenue ${noun}`];
    for (const cat of Object.keys(voice)) {
        const list = cards.filter(c => c.cat === cat && !highLow.includes(c.title));
        for (let i = 0; i < list.length; i += 4) { const v = voice[cat][(i / 4) % voice[cat].length]; push(cat, v[0], v[1], list.slice(i, i + 4)); }
        if (cat === 'Revenue') {
            push(cat, 'Highs and lows', 'Rollercoaster', highLow.map(find));
        }
    }
    push('Recap', 'That’s a wrap. Go take a bow.', 'Books closed', ['Total revenue', 'Net profit margin', 'New customers', 'Total transactions'].map(find));

    const canvas = $('story'), ctx = canvas.getContext('2d'); let index = 0;
    function shown(c) {
        if (c.type === 'name') return $('names').checked ? c.display : 'Hush-hush VIP';
        if (c.sensitive && !$('amounts').checked) return c.publicText || 'Top secret';
        return c.display;
    }
    function note(c) { if (c.cat === 'Achievements' || (c.sensitive && !$('amounts').checked)) return ''; if (c.type === 'name' && !($('names').checked && $('amounts').checked)) return ''; return c.sub; }
    function ink(hex) { const [r, g, b] = hex.slice(1).match(/../g).map(x => parseInt(x, 16)); return r * .299 + g * .587 + b * .114 > 145 ? C.primary : '#ffffff'; }
    function box(x, y, w, h, color, r = 36) { ctx.fillStyle = color; ctx.beginPath(); ctx.roundRect ? ctx.roundRect(x, y, w, h, r) : ctx.rect(x, y, w, h); ctx.fill(); }
    // Shrinks text until it fits on one line.
    function fit(text, x, y, width, size, color, weight = 800) { ctx.fillStyle = color; do { ctx.font = `${weight} ${size}px "Segoe UI", sans-serif`; size -= 2 } while (ctx.measureText(text).width > width && size > 24); ctx.fillText(text, x, y, width); }
    function wrap(text, x, y, width, lh) { let line = ''; for (const w of String(text).split(' ')) { const next = line ? line + ' ' + w : w; if (line && ctx.measureText(next).width > width) { ctx.fillText(line, x, y); y += lh; line = w } else line = next; } ctx.fillText(line, x, y); }
    // A different backdrop per chapter: bubbles, stripes or confetti.
    function backdrop(n, color) {
        ctx.save(); ctx.globalAlpha = .16; ctx.fillStyle = color;
        if (n % 3 === 0) for (const [x, y, r] of [[1000, 150, 280], [60, 1650, 220], [930, 1150, 90]]) { ctx.beginPath(); ctx.arc(x, y, r, 0, 7); ctx.fill(); }
        else if (n % 3 === 1) { ctx.rotate(-.5); for (let y = 0; y < 2600; y += 220)ctx.fillRect(-1000, y, 2600, 70); }
        else for (let i = 0; i < 70; i++) { ctx.save(); ctx.translate(i * 397 % 1080, i * 631 % 1920); ctx.rotate(i); ctx.fillRect(0, 0, 50, 18); ctx.restore(); }
        ctx.restore();
    }
    function draw() {
        const s = slides[index], fg = ink(s.color), [hero, ...rest] = s.items;
        ctx.textAlign = 'left'; ctx.fillStyle = s.color; ctx.fillRect(0, 0, 1080, 1920); backdrop(Object.keys(cats).indexOf(s.cat), fg);
        fit(`${s.cat}, ${data.label}`, 70, 130, 940, 38, fg, 600);
        ctx.fillStyle = fg; ctx.font = '900 86px "Segoe UI", sans-serif'; wrap(s.headline, 70, 260, 920, 104);
        box(55, 530, 970, 520, '#ffffff');
        fit(hero.title, 100, 620, 880, 42, C.primary, 600); fit(shown(hero), 100, 790, 880, 150, C.primary);
        if (note(hero)) fit(note(hero), 100, 860, 880, 34, C.slate, 400);
        // Charts follow the amounts switch because bar heights reveal amounts.
        if (hero.chart && $('amounts').checked) {
            const a = hero.chart, max = Math.max(0, ...a), min = Math.min(0, ...a), k = 130 / (max - min || 1), base = 890 + max * k;
            a.forEach((v, i) => { ctx.fillStyle = v < 0 ? C.cherry : C.teal; ctx.fillRect(105 + i * 870 / a.length, Math.min(base, base - v * k), 870 / a.length * .75, Math.max(3, Math.abs(v * k))); });
        }
        rest.forEach((c, i) => {
            const y = 1085 + i * 175; box(55, y, 970, 155, '#ffffff', 28); box(85, y + 30, 14, 95, C.gold, 7);
            fit(c.title, 125, y + 55, 860, 34, C.slate, 600); fit(shown(c), 125, y + 122, 860, 62, C.primary);
        });
        // The rubber stamp.
        ctx.save(); ctx.translate(820, 1690); ctx.rotate(-.16); ctx.strokeStyle = fg; ctx.lineWidth = 9; ctx.strokeRect(-200, -58, 400, 116); ctx.lineWidth = 3; ctx.strokeRect(-186, -45, 372, 90);
        ctx.textAlign = 'center'; fit(s.stamp, 0, 17, 340, 52, fg, 900); ctx.restore(); ctx.textAlign = 'left';
        if ($('company').checked) fit(data.companyName || '', 70, 1810, 940, 36, fg, 700);
        fit(`${data.softwareName || 'Accounting Wrapped'}`, 70, 1865, 940, 28, fg, 400);
        canvas.setAttribute('aria-label', `${s.headline}. ${s.items.map(c => `${c.title}: ${shown(c)}`).join('. ')}`);
        $('counter').textContent = `${index + 1} / ${slides.length}`; $('prev').disabled = index === 0; $('next').disabled = index === slides.length - 1;
        [...$('progress').children].forEach((b, i) => { b.classList.toggle('bg-primary', i === index); b.classList.toggle('bg-secondary-subtle', i !== index) });
    }
    function go(i) { index = Math.max(0, Math.min(slides.length - 1, i)); draw(); }
    function option(select, value) { const o = document.createElement('option'); o.value = o.textContent = value; select.append(o) }
    function el(tag, cls, text) { const e = document.createElement(tag); e.className = cls; e.textContent = text; return e }
    function tiles() {
        const f = $('filter').value; $('tiles').replaceChildren(); cards.filter(c => f === 'All categories' || c.cat === f).forEach(c => {
            const b = el('button', 'btn btn-outline-secondary w-100 h-100 text-start', ''); b.append(el('small', 'd-block', c.cat), el('span', 'd-block', c.title), el('strong', 'd-block text-break', c.display));
            b.onclick = () => { go(slides.findIndex(s => s.cat === c.cat && s.items.includes(c))); canvas.scrollIntoView({ block: 'center' }) };
            const col = el('div', 'col', ''); col.append(b); $('tiles').append(col);
        });
    }
    $('amounts').onchange = $('names').onchange = $('company').onchange = draw;
    $('prev').onclick = () => go(index - 1); $('next').onclick = () => go(index + 1); $('replay').onclick = () => go(0);
    $('filter').onchange = tiles;
    document.addEventListener('keydown', e => { if (['INPUT', 'SELECT', 'BUTTON'].includes(e.target.tagName)) return; if (e.key === 'ArrowRight') go(index + 1); if (e.key === 'ArrowLeft') go(index - 1) });
    const fileName = () => `wrapped-${String(data.started).slice(0, 10)}-to-${String(data.posted).slice(0, 10)}-${index + 1}.png`;
    function blob() { return new Promise((ok, no) => canvas.toBlob(b => b ? ok(b) : no(Error('PNG export failed. Try again.')), 'image/png')) }
    function save(b) { const url = URL.createObjectURL(b), a = document.createElement('a'); a.href = url; a.download = fileName(); a.click(); setTimeout(() => URL.revokeObjectURL(url), 1000) }
    $('download').onclick = async () => { try { save(await blob()); $('status').textContent = 'PNG download started.' } catch (e) { $('status').textContent = e.message } };
    $('video').onclick = async () => {
        const type = ['video/mp4', 'video/webm'].find(t => MediaRecorder.isTypeSupported(t));
        const stream = canvas.captureStream(30);
        const recorder = new MediaRecorder(stream, { mimeType: type, videoBitsPerSecond: 8_000_000 });
        const chunks = [], start = index;
        recorder.ondataavailable = e => chunks.push(e.data);
        const stopped = new Promise(resolve => recorder.onstop = resolve);
        $('video').disabled = true;
        $('status').textContent = 'Recording. Keep this window visible.';

        recorder.start();
        for (let i = 0; i < slides.length; i++) {
            go(i);
            const timer = setInterval(draw, 100);
            await new Promise(resolve => setTimeout(resolve, 3000));
            clearInterval(timer);
        }
        recorder.stop();
        await stopped;
        stream.getTracks().forEach(t => t.stop());

        const url = URL.createObjectURL(new Blob(chunks, { type }));
        const a = document.createElement('a');
        a.href = url;
        a.download = `accounting-wrapped.${type.split('/')[1]}`;
        a.click();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
        go(start);
        $('video').disabled = false;
        $('status').textContent = 'Video download started.';
    };
    $('share').onclick = async () => { try { const b = await blob(), file = new File([b], fileName(), { type: 'image/png' }); if (navigator.canShare?.({ files: [file] })) { await navigator.share({ files: [file], title: 'Accounting Wrapped' }); $('status').textContent = 'Share sheet closed.' } else { save(b); $('status').textContent = 'Sharing isn’t available here, so the PNG was downloaded.' } } catch (e) { $('status').textContent = e.name === 'AbortError' ? 'Sharing cancelled.' : 'Sharing failed. Use Download PNG.' } };
    $('yearLabel').textContent = data.label; $('companyLabel').textContent = data.companyName || '';
    option($('filter'), 'All categories'); for (const cat of Object.keys(cats)) { if (cards.some(c => c.cat === cat)) option($('filter'), cat); }
    slides.forEach((s, i) => { const b = el('button', 'btn p-0 py-1 flex-fill border-0', ''); b.setAttribute('aria-label', `Slide ${i + 1}: ${s.headline}`); b.onclick = () => go(i); $('progress').append(b) });
    for (const a of awards) { const p = el('span', 'badge text-bg-warning', a.title); p.title = a.description; $('achievements').append(p) }
    if (!awards.length) $('achievements').textContent = 'No achievements unlocked yet.';
    $('coverage').textContent = `${cards.length} metrics across ${slides.length} slides. ${missing.length} omitted because data is missing or not applicable.`; $('missing').textContent = missing.join(', ');
    draw(); tiles();
}

main();
