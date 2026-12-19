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
    createTable($("#apdexTable"), {"supportsControllersDiscrimination": true, "overall": {"data": [0.9997886728655959, 500, 1500, "Total"], "isController": false}, "titles": ["Apdex", "T (Toleration threshold)", "F (Frustration threshold)", "Label"], "items": [{"data": [1.0, 500, 1500, "Admin: Dashboard"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: My Orders"], "isController": false}, {"data": [1.0, 500, 1500, "Admin: Login"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Get Cart"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: List Products"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Place Order"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Search Products"], "isController": false}, {"data": [1.0, 500, 1500, "Admin: Get Orders"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: List Products"], "isController": false}, {"data": [1.0, 500, 1500, "Checkout"], "isController": true}, {"data": [0.9969199178644764, 500, 1500, "Admin: Update Order Status"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Product Details"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Add to Cart"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Filter Products by Category"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Login"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Add to Wishlist"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: List Categories"], "isController": false}]}, function(index, item){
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
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 7038, 0, 0.0, 10.558681443591924, 2, 539, 7.0, 16.0, 21.0, 49.219999999999345, 39.11738550466874, 206.5170837646593, 15.707795044325257], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["Admin: Dashboard", 488, 0, 0.0, 18.231557377049178, 9, 205, 15.0, 29.100000000000023, 35.0, 48.0, 2.726363600811205, 6.347986330121849, 2.3988804729793904], "isController": false}, {"data": ["Shopper: My Orders", 60, 0, 0.0, 5.4, 3, 19, 4.5, 8.899999999999999, 13.749999999999979, 19.0, 3.269398430688753, 10.081283715671317, 2.8830730301874454], "isController": false}, {"data": ["Admin: Login", 6, 0, 0.0, 106.66666666666667, 95, 127, 103.5, 127.0, 127.0, 127.0, 0.23895814249870564, 0.2538930264048747, 0.07094069855430324], "isController": false}, {"data": ["Shopper: Get Cart", 60, 0, 0.0, 5.183333333333333, 3, 15, 4.0, 8.0, 9.949999999999996, 15.0, 3.2500947944315044, 2.3282824264666053, 2.8628764693136883], "isController": false}, {"data": ["Guest: List Products", 983, 0, 0.0, 8.595116988809773, 4, 207, 7.0, 15.600000000000023, 18.0, 24.0, 5.466334497408635, 40.063733426871785, 1.0729816738077496], "isController": false}, {"data": ["Shopper: Place Order", 60, 0, 0.0, 36.73333333333333, 22, 156, 30.0, 53.0, 96.34999999999994, 156.0, 3.2434185631655765, 3.2428906630088115, 3.2244141575220286], "isController": false}, {"data": ["Guest: Search Products", 1007, 0, 0.0, 10.236345580933445, 4, 478, 7.0, 16.0, 19.0, 33.83999999999992, 5.633030704772134, 3.110794620231922, 1.1531519117762228], "isController": false}, {"data": ["Admin: Get Orders", 488, 0, 0.0, 13.110655737704914, 5, 83, 11.0, 18.100000000000023, 24.549999999999955, 39.22000000000003, 2.727719894468542, 127.7573490880584, 2.3734359628627644], "isController": false}, {"data": ["Shopper: List Products", 180, 0, 0.0, 8.877777777777771, 4, 227, 6.0, 13.900000000000006, 20.0, 77.95999999999958, 9.658206792938778, 70.80389899796104, 8.648999637817244], "isController": false}, {"data": ["Checkout", 60, 0, 0.0, 36.73333333333333, 22, 156, 30.0, 53.0, 96.34999999999994, 156.0, 3.243243243243243, 3.2427153716216215, 3.224239864864865], "isController": true}, {"data": ["Admin: Update Order Status", 487, 0, 0.0, 18.67351129363449, 8, 539, 10.0, 16.0, 26.599999999999966, 346.28000000000054, 2.7534191585958125, 2.2947570634106214, 2.5382917228516826], "isController": false}, {"data": ["Guest: Product Details", 983, 0, 0.0, 5.7212614445574825, 3, 51, 5.0, 8.0, 12.0, 17.0, 5.466760096544207, 2.779510615830803, 1.0229428916825165], "isController": false}, {"data": ["Shopper: Add to Cart", 180, 0, 0.0, 24.272222222222226, 10, 488, 13.0, 31.80000000000001, 45.0, 476.65999999999997, 9.641651936365097, 5.329481694252504, 9.016712615164176], "isController": false}, {"data": ["Guest: Filter Products by Category", 992, 0, 0.0, 7.490927419354834, 4, 244, 6.0, 11.0, 15.0, 21.069999999999936, 5.565904347240613, 9.391707444256793, 1.1299825574544964], "isController": false}, {"data": ["Shopper: Login", 12, 0, 0.0, 116.33333333333334, 93, 189, 100.5, 177.60000000000005, 189.0, 189.0, 0.6471793765505339, 0.7008476533006147, 0.19276338852335237], "isController": false}, {"data": ["Shopper: Add to Wishlist", 60, 0, 0.0, 15.749999999999998, 7, 84, 12.0, 20.9, 52.29999999999994, 84.0, 3.2367697038355723, 2.861727979851109, 2.9353244524464586], "isController": false}, {"data": ["Guest: List Categories", 992, 0, 0.0, 6.375, 2, 201, 5.0, 12.0, 14.0, 20.34999999999968, 5.565279834836856, 5.858761388627082, 1.032620281854495], "isController": false}]}, function(index, item){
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
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 7038, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
