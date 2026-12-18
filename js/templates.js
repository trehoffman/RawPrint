// Label templates for the RAW Print test page.
//
// Each language has groups of templates; each template is an array of lines.
// Sizes assume a 203 dpi printer (8 dots per mm). Labels larger than the loaded
// stock are cut off, not scaled.
//
// The SBPL templates come from the SATO Label Generator Service examples
// (https://github.com/trehoffman/SATO_Label_Generator_Service), in standard
// notation (<CMD>). The non-standard (^CMD) versions are converted from them.
//
// EPL templates leave the printer's label width (q) and length (Q) settings
// alone, because EPL saves those settings on the printer.

(function (global) {
    'use strict';

    var SBPL_SAMPLES = {
        'Hello World': [
            '<A><H>100<V>100<M>HELLO WORLD<Q>1<Z>'
        ],
        'Shipping label (4 × 4 in)': [
            '<A>',
            '<V>20<H>20<FW>0404V770H770',
            '<V>40<H>40<XS>FROM:',
            '<V>65<H>40<XM>ACME WIDGETS INC',
            '<V>95<H>40<XM>123 INDUSTRIAL WAY',
            '<V>125<H>40<XM>SPRINGFIELD, IL 62701',
            '<V>170<H>20<FW>04H770',
            '<V>190<H>40<XS>SHIP TO:',
            '<V>220<H>40<L>0202<XM>JANE DOE',
            '<V>280<H>40<L>0202<XM>456 MAIN STREET',
            '<V>340<H>40<L>0202<XM>ANYTOWN, CA 90210',
            '<V>420<H>20<FW>04H770',
            '<V>445<H>40<L>0101<XS>TRACKING NUMBER',
            '<V>475<H>60<BG>03150>H1Z999AA10123456784',
            '<V>640<H>60<XM>1Z 999 AA1 01 2345 6784',
            '<V>680<H>640<2D30>,M,04,1,0',
            '<DN>0018,1Z999AA10123456784',
            '<Q>1',
            '<Z>'
        ],
        'Product label (4 × 3 in)': [
            '<A>',
            '<V>30<H>30<L>0202<XM>HEX BOLT M8 X 40',
            '<V>100<H>30<L>0101<XM>STAINLESS STEEL, HEX HEAD',
            '<V>140<H>30<L>0101<XS>PART NO.',
            '<V>165<H>30<L>0202<XM>BLT-0840-SS',
            '<V>230<H>30<B>102100*BLT-0840-SS*',
            '<V>360<H>30<L>0101<XS>QTY',
            '<V>385<H>30<L>0202<XM>100 PCS',
            '<V>360<H>450<L>0101<XS>LOT',
            '<V>385<H>450<L>0202<XM>L240517',
            '<V>480<H>50<BD>3031004006381333931',
            '<V>480<H>500<2D50>,06,06,000,000',
            '<DN>0023,BLT-0840-SS|L240517|100',
            '<Q>1',
            '<Z>'
        ],
        'Price tag (3 × 2 in)': [
            '<A>',
            '<A1>V400H600',
            '<V>20<H>20<FW>0303V360H560',
            '<V>40<H>40<XM>ORGANIC BANANAS',
            '<V>75<H>40<XS>PER LB',
            '<V>110<H>40<$>A,150,150,0<$=>$0.69',
            '<V>285<H>60<BD>H0205004900000123',
            '<Q>1',
            '<Z>'
        ],
        'Asset tag (3 × 1.5 in)': [
            '<A>',
            '<A1>V300H600',
            '<V>20<H>20<FW>0404V260H560',
            '<V>36<H>40<XM>PROPERTY OF ACME',
            '<V>24<H>24<(>552,50',
            '<V>100<H>40<XS>ASSET NO.',
            '<V>125<H>40<L>0202<XM>IT-004217',
            '<V>100<H>420<2D30>,M,05,1,0',
            '<DN>0009,IT-004217',
            '<V>195<H>40<BG>02050>HIT-004217',
            '<Q>1',
            '<Z>'
        ]
    };

    // CL4NX feature demos. <Q>1 is added where the emulator examples left it out,
    // so a real printer prints one label.
    var SBPL_DEMOS = {
        'Fonts': [
            '<A>',
            '<V>20<H>20<P>2<L>0101<XU>XU FONT 5X9 DOTS',
            '<V>45<H>20<XS>XS FONT 17X17',
            '<V>75<H>20<XM>XM FONT 24X24',
            '<V>115<H>20<XB>0XB FONT 48',
            '<V>180<H>20<L>0202<M>M FONT X2',
            '<V>235<H>20<L>0101<WB>0WB FONT',
            '<V>280<H>20<X22>,X22 FONT',
            '<V>320<H>20<PR><XM>FIXED PITCH (PR)',
            '<V>360<H>20<OB>OCR-B 0123456789',
            '<V>400<H>20<$>A,60,60,0<$=>Outline A',
            '<V>480<H>20<$>B,50,60,1<$=>DESIGN 1',
            '<V>560<H>20<$>A,60,60,5<$=>Shadow',
            '<V>640<H>20<RD>B00,040,040,CG Triumvirate',
            '<V>700<H>20<RD>A02,040,040,CG Times Italic',
            '<Q>1',
            '<Z>'
        ],
        'Rotation': [
            '<A>',
            '<V>60<H>200<L>0202<XM>0 DEG',
            '<%>1<V>600<H>60<L>0202<XM>90 DEG',
            '<%>2<V>760<H>600<L>0202<XM>180 DEG',
            '<%>3<V>200<H>760<L>0202<XM>270 DEG',
            '<%>0<V>380<H>300<FW>02H200',
            '<Q>1',
            '<Z>'
        ],
        'Barcodes': [
            '<A>',
            '<V>20<H>30<B>102070*SATO-123*',
            '<V>20<H>420<D>002070A1234A',
            '<V>120<H>30<BD>20207012345678',
            '<V>120<H>420<BG>02070>GABC>C123456',
            '<V>220<H>40<BD>303080491234567890',
            '<V>220<H>460<BD>H0308001234567890',
            '<V>370<H>30<BC>0207008SATO-93X',
            '<V>370<H>420<BP>01234567890',
            '<V>470<H>30<BT>103060206',
            '<V>470<H>30<BW>01070*BT/BW RATIO*',
            '<V>580<H>30<BI>02070212345678901234567',
            '<V>580<H>560<D>4020704912345',
            '<XS>49123456',
            '<Q>1',
            '<Z>'
        ],
        'Lines and shapes': [
            '<A>',
            '<V>20<H>20<FW>0606V770H770',
            '<V>60<H>60<FW>04H690',
            '<V>100<H>60<FW>04V200',
            '<V>250<H>250<FC>,120,8,0,0',
            '<V>130<H>560<FT>,200,10,200,0',
            '<V>460<H>60<L>0202<XM>REVERSE',
            '<V>450<H>50<(>370,70',
            '<V>600<H>60<L>0202<XM>MIRROR',
            '<V>590<H>50<RM>0370,0070',
            '<Q>1',
            '<Z>'
        ],
        '2D codes': [
            '<A>',
            '<V>40<H>40<2D30>,M,06,1,0',
            '<DN>0027,https://www.sato-global.com',
            '<V>40<H>420<BQ>3010,112345',
            '<V>380<H>40<2D50>,08,08,000,000',
            '<DN>0010,0123456789',
            '<V>380<H>420<BX>01200606000000001',
            '<DC>SATO DATA MATRIX',
            '<V>620<H>40<2D10>,03,09,3,03,18',
            '<DN>0010,0123456789',
            '<Q>1',
            '<Z>'
        ],
        'Sequential numbering (3 labels)': [
            '<A>',
            '<V>50<H>50<L>0303<XM>SERIAL',
            '<V>200<H>50<F>001+001<L>0404<XM>0001',
            '<V>400<H>50<F>001+001<B>103100*0001*',
            '<Q>3',
            '<Z>'
        ],
        'Graphic and calendar': [
            '<A>',
            '<V>50<H>50<L>0808<G>H001001FF818181818181FF',
            '<V>60<H>200<L>0101<XM><WA>YYYY/MM/DD hh:mm',
            '<V>120<H>200<XM>+3 MONTHS:',
            '<V>120<H>380<XM><WP>M03<WA>YYYY/MM/DD',
            '<Q>1',
            '<Z>'
        ]
    };

    var ZPL_SAMPLES = {
        'Hello World': [
            '^XA^FO100,100^FDHELLO WORLD^XZ'
        ],
        'Shipping label (4 × 6 in)': [
            '^XA',
            '^PW812',
            '^LL1218',
            '^FO20,20^GB772,1178,4^FS',
            '^FO40,40^A0N,24,24^FDFROM:^FS',
            '^FO40,70^A0N,30,30^FDACME WIDGETS INC^FS',
            '^FO40,105^A0N,30,30^FD123 INDUSTRIAL WAY^FS',
            '^FO40,140^A0N,30,30^FDSPRINGFIELD, IL 62701^FS',
            '^FO20,190^GB772,4,4^FS',
            '^FO40,210^A0N,24,24^FDSHIP TO:^FS',
            '^FO40,245^A0N,50,50^FDJANE DOE^FS',
            '^FO40,305^A0N,50,50^FD456 MAIN STREET^FS',
            '^FO40,365^A0N,50,50^FDANYTOWN, CA 90210^FS',
            '^FO20,440^GB772,4,4^FS',
            '^FO40,465^A0N,24,24^FDTRACKING NUMBER^FS',
            '^FO60,500^BY2^BCN,150,Y,N,N^FD1Z999AA10123456784^FS',
            '^FO60,720^BQN,2,6^FDQA,1Z999AA10123456784^FS',
            '^XZ'
        ],
        'Product label (4 × 3 in)': [
            '^XA',
            '^PW812',
            '^LL609',
            '^FO30,30^A0N,50,50^FDHEX BOLT M8 X 40^FS',
            '^FO30,95^A0N,28,28^FDSTAINLESS STEEL, HEX HEAD^FS',
            '^FO30,140^A0N,22,22^FDPART NO.^FS',
            '^FO30,165^A0N,45,45^FDBLT-0840-SS^FS',
            '^FO30,225^BY2^B3N,N,100,Y,N^FDBLT-0840-SS^FS',
            '^FO30,380^A0N,22,22^FDQTY^FS',
            '^FO30,405^A0N,45,45^FD100 PCS^FS',
            '^FO300,380^A0N,22,22^FDLOT^FS',
            '^FO300,405^A0N,45,45^FDL240517^FS',
            '^FO600,370^BXN,6,200^FDBLT-0840-SS|L240517|100^FS',
            '^XZ'
        ],
        'Price tag (3 × 2 in)': [
            '^XA',
            '^PW600',
            '^LL400',
            '^FO20,20^GB560,360,3^FS',
            '^FO40,40^A0N,36,36^FDORGANIC BANANAS^FS',
            '^FO40,82^A0N,24,24^FDPER LB^FS',
            '^FO40,115^A0N,120,100^FD$0.69^FS',
            '^FO60,255^BY2^BUN,60,Y,N,N^FD00490000012^FS',
            '^XZ'
        ],
        'Asset tag (3 × 1.5 in)': [
            '^XA',
            '^PW600',
            '^LL300',
            '^FO20,20^GB560,260,4^FS',
            '^FO24,24^GB552,50,50^FS',
            '^FO40,36^A0N,30,30^FR^FDPROPERTY OF ACME^FS',
            '^FO40,95^A0N,22,22^FDASSET NO.^FS',
            '^FO40,120^A0N,45,45^FDIT-004217^FS',
            '^FO440,90^BQN,2,4^FDQA,IT-004217^FS',
            '^FO40,185^BY2^BCN,60,N,N,N^FDIT-004217^FS',
            '^XZ'
        ]
    };

    var EPL_SAMPLES = {
        'Hello World': [
            'N',
            'A100,100,0,3,1,1,N,"HELLO WORLD"',
            'P1,1'
        ],
        'Shipping label (4 × 6 in)': [
            'N',
            'X20,20,4,792,1198',
            'A40,40,0,2,1,1,N,"FROM:"',
            'A40,70,0,3,1,1,N,"ACME WIDGETS INC"',
            'A40,100,0,3,1,1,N,"123 INDUSTRIAL WAY"',
            'A40,130,0,3,1,1,N,"SPRINGFIELD, IL 62701"',
            'LO20,190,772,4',
            'A40,210,0,2,1,1,N,"SHIP TO:"',
            'A40,240,0,4,2,2,N,"JANE DOE"',
            'A40,300,0,4,2,2,N,"456 MAIN STREET"',
            'A40,360,0,4,2,2,N,"ANYTOWN, CA 90210"',
            'LO20,440,772,4',
            'A40,465,0,2,1,1,N,"TRACKING NUMBER"',
            'B60,500,0,1,2,2,150,B,"1Z999AA10123456784"',
            'P1,1'
        ],
        'Product label (4 × 3 in)': [
            'N',
            'A30,30,0,4,2,2,N,"HEX BOLT M8 X 40"',
            'A30,95,0,3,1,1,N,"STAINLESS STEEL, HEX HEAD"',
            'A30,140,0,2,1,1,N,"PART NO."',
            'A30,165,0,4,2,2,N,"BLT-0840-SS"',
            'B30,225,0,3,2,5,100,B,"BLT-0840-SS"',
            'A30,380,0,2,1,1,N,"QTY"',
            'A30,405,0,4,2,2,N,"100 PCS"',
            'A400,380,0,2,1,1,N,"LOT"',
            'A400,405,0,4,2,2,N,"L240517"',
            'P1,1'
        ],
        'Price tag (3 × 2 in)': [
            'N',
            'X20,20,3,580,380',
            'A40,40,0,4,2,2,N,"ORGANIC BANANAS"',
            'A40,95,0,2,1,1,N,"PER LB"',
            'A40,125,0,4,4,4,N,"$0.69"',
            'B60,250,0,UA0,2,2,60,B,"00490000012"',
            'P1,1'
        ],
        'Asset tag (3 × 1.5 in)': [
            'N',
            'X20,20,4,580,280',
            'A40,36,0,4,1,1,R," PROPERTY OF ACME "',
            'A40,95,0,2,1,1,N,"ASSET NO."',
            'A40,120,0,4,2,2,N,"IT-004217"',
            'B40,185,0,1,2,2,60,N,"IT-004217"',
            'P1,1'
        ]
    };

    function toNonStandard(lines) {
        return lines.map(function (line) {
            return line.replace(/<([^<>\r\n]{1,5})>/g, '^$1');   // <V>100 becomes ^V100
        });
    }

    function convertAll(templates) {
        var out = {};
        Object.keys(templates).forEach(function (name) {
            out[name] = toNonStandard(templates[name]);
        });
        return out;
    }

    // EPL runs each command when it reads the line feed after it, so it needs a trailing one.
    function withTrailingNewline(templates) {
        var out = {};
        Object.keys(templates).forEach(function (name) {
            out[name] = templates[name].concat('');
        });
        return out;
    }

    global.RAW_PRINT_LANGUAGES = [
        {
            id: 'epl',
            name: 'EPL',
            groups: [{ label: 'Sample labels', templates: withTrailingNewline(EPL_SAMPLES) }]
        },
        {
            id: 'zpl',
            name: 'ZPL',
            groups: [{ label: 'Sample labels', templates: ZPL_SAMPLES }]
        },
        {
            id: 'sbpl',
            name: 'SBPL',
            groups: [
                { label: 'Sample labels', templates: SBPL_SAMPLES },
                { label: 'Feature demos (CL4NX)', templates: SBPL_DEMOS }
            ]
        },
        {
            id: 'sbpl-ns',
            name: 'SBPL (Non-Standard)',
            groups: [
                { label: 'Sample labels', templates: convertAll(SBPL_SAMPLES) },
                { label: 'Feature demos (CL4NX)', templates: convertAll(SBPL_DEMOS) }
            ]
        }
    ];
})(window);
