import React, { useState } from 'react';
import { Table, Button } from 'react-bootstrap';

interface GridCreatorProps {
    columns: string[];
    data: Array<Record<string, string | number>>;
    rowsPerPage?: number;  // Optional: to customize rows per page
}

const GridCreator: React.FC<GridCreatorProps> = ({ columns, data, rowsPerPage = 5 }) => {
    const [sortedData, setSortedData] = useState(data);
    const [sortOrder, setSortOrder] = useState<'asc' | 'desc' | null>(null);
    const [sortColumn, setSortColumn] = useState<string | null>(null);
    const [currentPage, setCurrentPage] = useState(1);

    // Handle sorting
    const handleSort = (column: string) => {
        const order = sortColumn === column && sortOrder === 'asc' ? 'desc' : 'asc';
        setSortOrder(order);
        setSortColumn(column);

        const sorted = [...data].sort((a, b) => {
            if (a[column] < b[column]) return order === 'asc' ? -1 : 1;
            if (a[column] > b[column]) return order === 'asc' ? 1 : -1;
            return 0;
        });
        setSortedData(sorted);
    };

    // Handle pagination
    const totalPages = Math.ceil(sortedData.length / rowsPerPage);
    const startIndex = (currentPage - 1) * rowsPerPage;
    const currentData = sortedData.slice(startIndex, startIndex + rowsPerPage);

    const handlePageChange = (newPage: number) => {
        if (newPage > 0 && newPage <= totalPages) {
            setCurrentPage(newPage);
        }
    };

    return (
        <div className="container mt-5">
            <Table striped bordered hover responsive>
                <thead>
                    <tr>
                        {columns.map((column, index) => (
                            <th
                                key={index}
                                onClick={() => handleSort(column)}
                                style={{ cursor: 'pointer' }}
                            >
                                {column} {sortColumn === column && (sortOrder === 'asc' ? '🔼' : '🔽')}
                            </th>
                        ))}
                    </tr>
                </thead>
                <tbody>
                    {currentData.map((row, rowIndex) => (
                        <tr key={rowIndex}>
                            {columns.map((column, colIndex) => (
                                <td key={colIndex}>{row[column]}</td>
                            ))}
                        </tr>
                    ))}
                </tbody>
            </Table>
            <div className="pagination-controls">
                <Button onClick={() => handlePageChange(currentPage - 1)} disabled={currentPage === 1}>
                    Prev
                </Button>
                <span>Page {currentPage} of {totalPages}</span>
                <Button onClick={() => handlePageChange(currentPage + 1)} disabled={currentPage === totalPages}>
                    Next
                </Button>
            </div>
        </div>
    );
};

export default GridCreator;
