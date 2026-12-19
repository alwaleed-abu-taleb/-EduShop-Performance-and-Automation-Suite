/*
   Licensed to the Apache Software Foundation (ASF) under one or more
   contributor license agreements.  See the NOTICE file distributed with
   this work for additional information regarding copyright ownership.
   The ASF licenses this file to You under the Apache License, Version 2.0
   (the "License"); you may not use this file except in compliance with
   the License.  You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/
var showControllersOnly = false;
var seriesFilter = "";
var filtersOnlySampleSeries = true;

/*
 * Add header in statistics table to group metrics by category
 * format
 *
 */
function summaryTableHeader(header) {
    var newRow = header.insertRow(-1);
    newRow.className = "tablesorter-no-sort";
    var cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Requests";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 3;
    cell.innerHTML = "Executions";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 7;
    cell.innerHTML = "Response Times (ms)";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Throughput";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 2;
    cell.innerHTML = "Network (KB/sec)";
    newRow.appendChild(cell);
}

/*
 * Populates the table identified by id parameter with the specified data and
 * format
 *
 */
function createTable(table, info, formatter, defaultSorts, seriesIndex, headerCreator) {
    var tableRef = table[0];

    // Create header and populate it with data.titles array
    var header = tableRef.createTHead();

    // Call callback is available
    if(headerCreator) {
        headerCreator(header);
    }

    var newRow = header.insertRow(-1);
    for (var index = 0; index < info.titles.length; index++) {
        var cell = document.createElement('th');
        cell.innerHTML = info.titles[index];
        newRow.appendChild(cell);
    }

    var tBody;

    // Create overall body if defined
    if(info.overall){
        tBody = document.createElement('tbody');
        tBody.className = "tablesorter-no-sort";
        tableRef.appendChild(tBody);
        var newRow = tBody.insertRow(-1);
        var data = info.overall.data;
        for(var index=0;index < data.length; index++){
            var cell = newRow.insertCell(-1);
            cell.innerHTML = formatter ? formatter(index, data[index]): data[index];
        }
    }

    // Create regular body
    tBody = document.createElement('tbody');
    tableRef.appendChild(tBody);

    var regexp;
    if(seriesFilter) {
        regexp = new RegExp(seriesFilter, 'i');
    }
    // Populate body with data.items array
    for(var index=0; index < info.items.length; index++){
        var item = info.items[index];
        if((!regexp || filtersOnlySampleSeries && !info.supportsControllersDiscrimination || regexp.test(item.data[seriesIndex]))
                &&
                (!showControllersOnly || !info.supportsControllersDiscrimination || item.isController)){
            if(item.data.length > 0) {
                var newRow = tBody.insertRow(-1);
                for(var col=0; col < item.data.length; col++){
                    var cell = newRow.insertCell(-1);
                    cell.innerHTML = formatter ? formatter(col, item.data[col]) : item.data[col];
                }
            }
        }
    }

    // Add support of columns sort
    table.tablesorter({sortList : defaultSorts});
}

$(document).ready(function() {

    // Customize table sorter default options
    $.extend( $.tablesorter.defaults, {
        theme: 'blue',
        cssInfoBlock: "tablesorter-no-sort",
        widthFixed: true,
        widgets: ['zebra']
    });

    var data = {"OkPercent": 100.0, "KoPercent": 0.0};
    var dataset = [
        {
            "label" : "FAIL",
            "data" : data.KoPercent,
            "color" : "#FF6347"
        },
        {
            "label" : "PASS",
            "data" : data.OkPercent,
            "color" : "#9ACD32"
        }];
    $.plot($("#flot-requests-summary"), dataset, {
        series : {
            pie : {
                show : true,
                radius : 1,
                label : {
                    show : true,
                    radius : 3 / 4,
                    formatter : function(label, series) {
                        return '<div style="font-size:8pt;text-align:center;padding:2px;color:white;">'
                            + label
                            + '<br/>'
                            + Math.round10(series.percent, -2)
                            + '%</div>';
                    },
                    background : {
                        opacity : 0.5,
                        color : '#000'
                    }
                }
            }
        },
        legend : {
            show : true
        }
    });

    // Creates APDEX table
    createTable($("#apdexTable"), {"supportsControllersDiscrimination": true, "overall": {"data": [1.0, 500, 1500, "Total"], "isController": false}, "titles": ["Apdex", "T (Toleration threshold)", "F (Frustration threshold)", "Label"], "items": [{"data": [1.0, 500, 1500, "Admin: Dashboard"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: My Orders"], "isController": false}, {"data": [1.0, 500, 1500, "Admin: Login"], "isController": false}, {"data": [1.0, 500, 1500, "Oversell: Login"], "isController": false}, {"data": [1.0, 500, 1500, "Oversell: Add to Cart"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Get Cart"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: List Products"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Place Order"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Search Products"], "isController": false}, {"data": [1.0, 500, 1500, "Admin: Get Orders"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: List Products"], "isController": false}, {"data": [1.0, 500, 1500, "Checkout"], "isController": true}, {"data": [1.0, 500, 1500, "Admin: Update Order Status"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Add to Cart"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Product Details"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Filter Products by Category"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Login"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Add to Wishlist"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: List Categories"], "isController": false}, {"data": [1.0, 500, 1500, "Oversell Place Order"], "isController": false}]}, function(index, item){
        switch(index){
            case 0:
                item = item.toFixed(3);
                break;
            case 1:
            case 2:
                item = formatDuration(item);
                break;
        }
        return item;
    }, [[0, 0]], 3);

    // Create statistics table
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 6171, 0, 0.0, 12.492626802787223, 3, 282, 9.0, 22.0, 30.0, 75.27999999999975, 20.567326247587815, 113.51455625872804, 8.38660179905779], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["Admin: Dashboard", 414, 0, 0.0, 21.792270531400973, 10, 119, 18.0, 35.5, 39.0, 63.700000000000045, 1.3805061856013872, 3.2234052225399314, 1.2146836652605957], "isController": false}, {"data": ["Shopper: My Orders", 60, 0, 0.0, 9.499999999999996, 3, 36, 7.0, 21.29999999999999, 28.849999999999987, 36.0, 2.320634306710501, 9.500776566428156, 2.046418729452717], "isController": false}, {"data": ["Admin: Login", 3, 0, 0.0, 130.33333333333334, 97, 182, 112.0, 182.0, 182.0, 182.0, 0.14863258026159332, 0.1579221165279429, 0.04412529726516052], "isController": false}, {"data": ["Oversell: Login", 10, 0, 0.0, 109.5, 90, 137, 106.5, 136.4, 137.0, 137.0, 9.910802775024777, 10.819615646679882, 2.9616266105054514], "isController": false}, {"data": ["Oversell: Add to Cart", 10, 0, 0.0, 26.8, 14, 107, 18.0, 98.70000000000003, 107.0, 107.0, 10.976948408342482, 4.133507135016465, 10.31232848518112], "isController": false}, {"data": ["Shopper: Get Cart", 60, 0, 0.0, 7.933333333333334, 3, 45, 5.0, 13.899999999999999, 29.39999999999995, 45.0, 2.3064503728761436, 1.6504033885600062, 2.031658433920197], "isController": false}, {"data": ["Guest: List Products", 871, 0, 0.0, 11.365097588978184, 4, 41, 8.0, 22.0, 23.0, 30.0, 2.9375855812102447, 21.52144460134333, 0.5766159197492765], "isController": false}, {"data": ["Shopper: Place Order", 60, 0, 0.0, 63.45, 28, 181, 50.0, 122.19999999999999, 161.7, 181.0, 2.3048555623847573, 2.303129921826982, 2.291350549323909], "isController": false}, {"data": ["Guest: Search Products", 863, 0, 0.0, 11.119351100811118, 4, 92, 8.0, 21.0, 22.0, 25.720000000000027, 2.8928861148170744, 1.6037999142274353, 0.5920073388548462], "isController": false}, {"data": ["Admin: Get Orders", 413, 0, 0.0, 15.322033898305078, 6, 113, 13.0, 18.0, 33.299999999999955, 79.60000000000014, 1.3833065380493035, 71.08484985744072, 1.2036387943378215], "isController": false}, {"data": ["Shopper: List Products", 180, 0, 0.0, 10.177777777777777, 4, 44, 8.0, 19.900000000000006, 26.94999999999999, 42.379999999999995, 6.863156289320166, 50.29272672246159, 6.146010075494719], "isController": false}, {"data": ["Checkout", 60, 0, 0.0, 63.45, 28, 181, 50.0, 122.19999999999999, 161.7, 181.0, 2.3048555623847573, 2.303129921826982, 2.291350549323909], "isController": true}, {"data": ["Admin: Update Order Status", 412, 0, 0.0, 13.655339805825236, 8, 282, 10.0, 17.0, 28.0, 84.35000000000002, 1.3944688326062014, 1.379343753490403, 1.285525955058842], "isController": false}, {"data": ["Shopper: Add to Cart", 180, 0, 0.0, 28.850000000000012, 11, 112, 21.5, 57.900000000000006, 70.94999999999999, 104.70999999999998, 6.864726745738149, 3.792694488673201, 6.419703851397735], "isController": false}, {"data": ["Guest: Product Details", 871, 0, 0.0, 6.856486796785302, 3, 59, 6.0, 11.0, 14.0, 27.11999999999989, 2.9377441093339987, 1.493565595213602, 0.5496741941440743], "isController": false}, {"data": ["Guest: Filter Products by Category", 843, 0, 0.0, 8.869513641755645, 4, 61, 8.0, 15.0, 18.0, 21.0, 2.8561070887697055, 4.7796497129070294, 0.5789755007504481], "isController": false}, {"data": ["Shopper: Login", 8, 0, 0.0, 115.0, 93, 157, 109.0, 157.0, 157.0, 157.0, 0.3409042485191972, 0.36907712159628414, 0.10153886308433119], "isController": false}, {"data": ["Shopper: Add to Wishlist", 60, 0, 0.0, 20.450000000000003, 9, 120, 15.0, 36.8, 50.699999999999974, 120.0, 2.2997316979685705, 2.3190832814296667, 2.0853670587389805], "isController": false}, {"data": ["Guest: List Categories", 843, 0, 0.0, 8.04389086595493, 3, 44, 6.0, 15.0, 16.0, 21.0, 2.8560296783155183, 3.006640618382938, 0.5299273817186997], "isController": false}, {"data": ["Oversell Place Order", 10, 0, 0.0, 61.2, 33, 76, 67.0, 76.0, 76.0, 76.0, 131.57894736842104, 90.03649259868422, 131.8359375], "isController": false}]}, function(index, item){
        switch(index){
            // Errors pct
            case 3:
                item = item.toFixed(2) + '%';
                break;
            // Mean
            case 4:
            // Mean
            case 7:
            // Median
            case 8:
            // Percentile 1
            case 9:
            // Percentile 2
            case 10:
            // Percentile 3
            case 11:
            // Throughput
            case 12:
            // Kbytes/s
            case 13:
            // Sent Kbytes/s
                item = item.toFixed(2);
                break;
        }
        return item;
    }, [[0, 0]], 0, summaryTableHeader);

    // Create error table
    createTable($("#errorsTable"), {"supportsControllersDiscrimination": false, "titles": ["Type of error", "Number of errors", "% in errors", "% in all samples"], "items": []}, function(index, item){
        switch(index){
            case 2:
            case 3:
                item = item.toFixed(2) + '%';
                break;
        }
        return item;
    }, [[1, 1]]);

        // Create top5 errors by sampler
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 6171, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
