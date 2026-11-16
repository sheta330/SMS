const fs = require('fs');

// Read Arabic file
let arContent = fs.readFileSync('C:/Users/DELL/source/repos/SMS/FE/public/assets/i18n/ar.json', 'utf8');

// Remove BOM
arContent = arContent.replace(/^\uFEFF/, '');

// Remove control characters (0x00-0x1F, 0x7F-0x9F) but preserve Arabic letters
// We'll replace them with spaces or remove them
let fixed = arContent.replace(/[\u0000-\u001F\u007F-\u009F]/g, '');

// Remove/replace replacement characters (U+FFFD) with spaces
fixed = fixed.replace(/\uFFFD/g, ' ');

// Now parse and collect keys
try {
    let arJson = JSON.parse(fixed);
    console.log('Arabic JSON parsed successfully after fixing control chars and replacement chars!');
    
    const collectKeys = (obj, prefix = '') => {
        let keys = [];
        for (const key of Object.keys(obj)) {
            const fullKey = prefix ? prefix + '.' + key : key;
            if (typeof obj[key] === 'object' && obj[key] !== null && !Array.isArray(obj[key])) {
                keys = keys.concat(collectKeys(obj[key], fullKey));
            } else {
                keys.push(fullKey);
            }
        }
        return keys;
    };
    
    console.log('Arabic keys:');
    console.log(JSON.stringify(collectKeys(arJson), null, 2));
    
    // Also get English keys from the earlier analysis
    const fs2 = require('fs');
    let enContent = fs2.readFileSync('C:/Users/DELL/source/repos/SMS/FE/public/assets/i18n/en.json', 'utf8');
    enContent = enContent.replace(/^\uFEFF/, '');
    let enJson = JSON.parse(enContent);
    
    const enKeys = collectKeys(enJson);
    
    // Get Arabic keys
    const arKeys = collectKeys(arJson);
    
    // Find missing keys (in English but not in Arabic)
    const missingInArabic = enKeys.filter(key => !arKeys.includes(key));
    console.log('\n--- Keys missing in Arabic ---');
    console.log(missingInArabic.length + ' keys missing in Arabic:');
    console.log(missingInArabic.slice(0, 50).join('\n'));
    
    if (missingInArabic.length > 50) {
        console.log('... and ' + (missingInArabic.length - 50) + ' more');
    }
    
    // Find extra keys (in Arabic but not in English)
    const extraInArabic = arKeys.filter(key => !enKeys.includes(key));
    console.log('\n--- Extra keys only in Arabic ---');
    console.log(extraInArabic.length + ' keys only in Arabic:');
    console.log(extraInArabic.join('\n'));
    
} catch (e) {
    console.log('Error parsing fixed Arabic JSON:', e.message);
    // Show first 200 chars of fixed content
    console.log('Fixed content first 200 chars:', JSON.stringify(fixed.substring(0, 200)));
}