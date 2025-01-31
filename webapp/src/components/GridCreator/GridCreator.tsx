import React from 'react';
import { Table } from 'react-bootstrap';

interface GridCreatorProps {
    columns: string[];
    data: Array<Record<string, string | number>>;
}

const GridCreator: React.FC<GridCreatorProps> = ({ columns, data }) => {
    return (
        <div className="container mt-5">
            <Table striped bordered hover responsive>
                <thead>
                    <tr>
                        {columns.map((column, index) => (
                            <th key={index}>{column}</th>
                        ))}
                    </tr>
                </thead>
                <tbody>
                    {data.map((row, rowIndex) => (
                        <tr key={rowIndex}>
                            {columns.map((column, colIndex) => (
                                <td key={colIndex}>{row[column]}</td>
                            ))}
                        </tr>
                    ))}
                </tbody>
            </Table>
        </div>
    );
};

export default GridCreator;
