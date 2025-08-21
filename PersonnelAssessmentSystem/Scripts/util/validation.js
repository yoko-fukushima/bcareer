var validation = {};

validation.getExtension = function(filename) {
    var pos = filename.lastIndexOf('.');
    if (pos === -1) return '';
    return filename.slice(pos + 1);
}

$.validator.addMethod('stringlengthbytes',
    function (value, element, param) {
        if (value === '') { return true; }

        const lengthBytes = value.bytes()
        const maxBytes = parseInt(param, 10)
        if (lengthBytes <= maxBytes) {
            return true;
        }
        return false;
    }
);

$.validator.unobtrusive.adapters.addSingleVal('stringlengthbytes', 'opts')

$.validator.addMethod('fileupload',
    function (value, element, params) {
        if (value === '') { return true; }

        // check extensions
        const targetFileExtension = validation.getExtension(value);
        const extensions = params['extensions'].split(';');
        let isContain = false
        for (let i = 0; i < extensions.length; i++) { 
            if (targetFileExtension.toLowerCase() === extensions[i].toLowerCase()) {
                isContain = true;
                break;
            }
        }
        if (!isContain){return false;}

        // check bytes
        for (let i = 0; i < element.files.length; i++) { 
            const fsize = element.files.item(i).size; 
            if (fsize > params['maxbytes']) { 
                return false;
            } 
        } 

        return true;
    }
);

$.validator.unobtrusive.adapters.add(
    'fileupload',
    ['extensions', 'maxbytes'],
    function (options) {
        options.rules['fileupload'] = options.params;
        options.messages['fileupload'] = options.message;
    }
);

String.prototype.bytes = function () {
    let length = 0;
    for (let i = 0; i < this.length; i++) {
        let c = this.charCodeAt(i);

        // 改行コードの場合
        // UNIX      <LF>     0A
        // Macintosh <CR>     0D
        // Windows   <CR><LF> 0D 0A
        // UNIX, Macintoshの場合、改行コードがLF、CRのため1バイト扱いになるが、
        // サーバ側では2バイト扱いとなるため、カウントを2バイトとする。
        if (c == 0xa) {
            length += 2;
        } else if (c == 0xd) {
            length += 2;
            // Windowsの改行コードの場合、
            // 改行コードを読み飛ばす。
            if (i + 1 >= this.length && this.chartCodeAt(i + 1) == 0xa) {
                i++;
            }
        } else if ((c >= 0x0 && c < 0x81) || (c === 0xf8f0) || (c >= 0xff61 && c < 0xffa0) || (c >= 0xf8f1 && c < 0xf8f4)) {
            length += 1;
        } else {
            length += 2;
        }
    }
    return length;
};