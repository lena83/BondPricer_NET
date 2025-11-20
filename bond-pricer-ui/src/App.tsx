import { useState } from "react";
import {
    Container,
    TextField,
    Button,
    Card,
    CardContent,
    Typography,
    Stack,
} from "@mui/material";

function App() {

    type BondPriceDto = {
        isin: string;
        settlementDate: string;
        cleanPrice: number;
        dirtyPrice: number;
        accruedInterest: number;
    };

    const [isin, setIsin] = useState("");
    const [settlementDate, setSettlementDate] = useState(
        new Date().toISOString().slice(0, 10)
    );
    const [data, setData] = useState<BondPriceDto | null>(null);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        setData(null);

        if (!isin.trim()) {
            setError("Please enter an ISIN.");
            return;
        }

        setLoading(true);
       // https://localhost:7032/Bonds
        try {
            const url = `https://localhost:7032/Bonds/${encodeURIComponent(
                isin.trim()
            )}/prices?settlementDate=${settlementDate}`;

            const res = await fetch(url);

            if (!res.ok) {
                if (res.status === 404) {
                    throw new Error("Bond not found.");
                }
                throw new Error(`Error ${res.status}: ${res.statusText}`);
            }

            const json = (await res.json()) as BondPriceDto;
            setData(json);
        } catch (err: any) {
            setError(err.message ?? "Something went wrong.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <Container maxWidth="sm" sx={{ mt: 4 }}>
            <Card>
                <CardContent>
                    <Typography variant="h5" gutterBottom>
                        Bond Pricer
                    </Typography>

                    <Stack component="form" spacing={2} onSubmit={handleSubmit}>
                        <TextField
                            label="ISIN"
                            value={isin}
                            onChange={(e) => setIsin(e.target.value)}
                            fullWidth
                        />
                        <TextField
                            label="Settlement Date"
                            type="date"
                            value={settlementDate}
                            onChange={(e) => setSettlementDate(e.target.value)}
                            InputLabelProps={{ shrink: true }}
                            fullWidth
                        />
                        <Button type="submit" variant="contained">
                            Get Prices
                        </Button>
                    </Stack>
                    {loading && <p>Loading...</p>}

                    {error && (
                        <p style={{ color: "red" }}>
                            {error}
                        </p>
                    )}

                    {data && (
                        <div style={{ marginTop: "1rem" }}>
                            <p><strong>ISIN:</strong> {data.isin}</p>
                            <p><strong>Settlement:</strong> {new Date(data.settlementDate).toLocaleDateString()}</p>
                            <p><strong>Dirty Price:</strong> {data.dirtyPrice.toFixed(4)}</p>
                            <p><strong>Accrued Interest:</strong> {data.accruedInterest.toFixed(4)}</p>
                            <p><strong>Clean Price:</strong> {data.cleanPrice.toFixed(4)}</p>
                        </div>
                    )}
                </CardContent>
            </Card>
        </Container>
    );


}

export default App;